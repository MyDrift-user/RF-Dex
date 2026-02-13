using RF_DEX.Core;

namespace RF_DEX.Settings;

static class AppSettings
{
    private const string RegistryKey  = @"Software\RF-DEX";
    private const string StartupKey   = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupName  = "RF-DEX";

    public static void Save()
    {
        using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RegistryKey);
        key.SetValue("Strength", ScreenFilter.Strength, Microsoft.Win32.RegistryValueKind.DWord);
        key.SetValue("IsActive", ScreenFilter.IsActive ? 1 : 0, Microsoft.Win32.RegistryValueKind.DWord);
    }

    public static (int strength, bool isActive) Load()
    {
        using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RegistryKey);
        if (key == null) return (30, true);
        int strength = (int)(key.GetValue("Strength", 30) ?? 30);
        int active   = (int)(key.GetValue("IsActive",  1)  ?? 1);
        return (Math.Clamp(strength, 0, 100), active != 0);
    }

    public static bool GetStartWithWindows()
    {
        using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(StartupKey);
        return key?.GetValue(StartupName) != null;
    }

    public static void SetStartWithWindows(bool enable)
    {
        using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(StartupKey);
        if (enable)
            key.SetValue(StartupName, $"\"{Environment.ProcessPath}\"", Microsoft.Win32.RegistryValueKind.String);
        else
            key.DeleteValue(StartupName, throwOnMissingValue: false);
    }
}
