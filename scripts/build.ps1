<#
.SYNOPSIS
    Builds RF-DEX installers and portable executable locally.

.DESCRIPTION
    Produces three artifacts in the repo root artifacts/ folder:
      - RF-DEX-<version>-portable.exe   (single-file, self-contained)
      - RF-DEX-<version>-setup.exe      (Inno Setup installer)
      - RF-DEX-<version>.msi            (WiX MSI installer)

.PARAMETER Version
    Version string (e.g. "1.2.3"). Defaults to the version in the .csproj.

.PARAMETER Targets
    Which artifacts to build. Accepts one or more of: portable, inno, msi, all.
    Defaults to "all".

.EXAMPLE
    .\scripts\build.ps1
    .\scripts\build.ps1 -Version 1.2.0
    .\scripts\build.ps1 -Targets portable,msi
#>
param(
    [string]$Version = "",
    [ValidateSet("portable", "inno", "msi", "all")]
    [string[]]$Targets = @("all")
)

$ErrorActionPreference = "Stop"
$Root        = Resolve-Path "$PSScriptRoot\.."
$CsprojPath  = "$Root\src\RF-DEX\RF-DEX.csproj"
$ArtifactDir = "$Root\artifacts"
$AppDir      = "$ArtifactDir\app"
$PortableDir = "$ArtifactDir\portable"

# ── Resolve version ──────────────────────────────────────────────────────────
if (-not $Version) {
    [xml]$csproj = Get-Content $CsprojPath
    $Version = $csproj.Project.PropertyGroup.Version | Select-Object -First 1
    if (-not $Version) { $Version = "1.0.0" }
}
Write-Host "Building RF-DEX v$Version" -ForegroundColor Cyan

$buildAll     = $Targets -contains "all"
$buildPortable = $buildAll -or ($Targets -contains "portable")
$buildInno     = $buildAll -or ($Targets -contains "inno")
$buildMsi      = $buildAll -or ($Targets -contains "msi")

# ── Clean / create artifact dirs ─────────────────────────────────────────────
if (Test-Path $ArtifactDir) { Remove-Item $ArtifactDir -Recurse -Force }
New-Item -ItemType Directory $ArtifactDir | Out-Null

# ── Portable EXE ─────────────────────────────────────────────────────────────
if ($buildPortable) {
    Write-Host "`nBuilding portable EXE..." -ForegroundColor Yellow
    New-Item -ItemType Directory $PortableDir | Out-Null
    dotnet publish $CsprojPath `
        -c Release `
        -r win-x64 `
        --self-contained true `
        -p:PublishSingleFile=true `
        -p:IncludeNativeLibrariesForSelfExtract=true `
        -p:Version=$Version `
        -o $PortableDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish (portable) failed" }
    Move-Item "$PortableDir\RF-DEX.exe" "$ArtifactDir\RF-DEX-$Version-portable.exe"
    Remove-Item $PortableDir -Recurse -Force
    Write-Host "  -> artifacts\RF-DEX-$Version-portable.exe" -ForegroundColor Green
}

# ── Framework-dependent publish (shared by Inno + MSI) ───────────────────────
if ($buildInno -or $buildMsi) {
    Write-Host "`nBuilding framework-dependent binaries..." -ForegroundColor Yellow
    New-Item -ItemType Directory $AppDir | Out-Null
    dotnet publish $CsprojPath `
        -c Release `
        -r win-x64 `
        --self-contained false `
        -p:Version=$Version `
        -o $AppDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish (app) failed" }
}

# ── Inno Setup EXE installer ──────────────────────────────────────────────────
if ($buildInno) {
    Write-Host "`nBuilding Inno Setup installer..." -ForegroundColor Yellow
    $iscc = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
    if (-not (Test-Path $iscc)) {
        Write-Warning "Inno Setup not found at: $iscc"
        Write-Warning "Install it from https://jrsoftware.org/isinfo.php or via: choco install innosetup"
    } else {
        & $iscc `
            /DAppVersion=$Version `
            "/DSourceDir=$AppDir" `
            "/DOutputDir=$ArtifactDir" `
            "$Root\installer\setup.iss"
        if ($LASTEXITCODE -ne 0) { throw "ISCC.exe failed" }
        Write-Host "  -> artifacts\RF-DEX-$Version-setup.exe" -ForegroundColor Green
    }
}

# ── MSI (WiX v4) ─────────────────────────────────────────────────────────────
if ($buildMsi) {
    Write-Host "`nBuilding MSI..." -ForegroundColor Yellow
    $wix = Get-Command wix -ErrorAction SilentlyContinue
    if (-not $wix) {
        Write-Warning "WiX tool not found. Install it with:"
        Write-Warning "  dotnet tool install --global wix"
        Write-Warning "  wix extension add -g WixToolset.UI.wixext/6.0.2"
        Write-Warning "  wix extension add -g WixToolset.Util.wixext/6.0.2"
    } else {
        wix build "$Root\installer\installer.wxs" `
            -ext WixToolset.UI.wixext `
            -ext WixToolset.Util.wixext `
            -d Version=$Version `
            "-d" "SourceDir=$AppDir" `
            "-d" "RepoRoot=$Root" `
            -o "$ArtifactDir\RF-DEX-$Version.msi"
        if ($LASTEXITCODE -ne 0) { throw "wix build failed" }
        Write-Host "  -> artifacts\RF-DEX-$Version.msi" -ForegroundColor Green
    }
}

# ── Cleanup shared app dir ────────────────────────────────────────────────────
if (($buildInno -or $buildMsi) -and (Test-Path $AppDir)) {
    Remove-Item $AppDir -Recurse -Force
}

Write-Host "`nDone! Artifacts are in: $ArtifactDir" -ForegroundColor Cyan
