using RF_DEX.Core;
using RF_DEX.Settings;

namespace RF_DEX.UI;

static class TrayIcon
{
    private static NotifyIcon? _icon;

    public static void Initialise()
    {
        _icon = new NotifyIcon
        {
            Text    = FormatTooltip(),
            Icon    = LoadIcon(),
            Visible = true
        };

        _icon.ContextMenuStrip = TrayMenu.Build(onToggle: () =>
        {
            UpdateText();
            TrayMenu.UpdateStrengthLabel();
        });

        _icon.DoubleClick += (_, _) =>
        {
            ScreenFilter.Toggle();
            AppSettings.Save();
            UpdateText();
            TrayMenu.UpdateStrengthLabel();
        };
    }

    public static void UpdateText()
    {
        if (_icon != null)
            _icon.Text = FormatTooltip();
    }

    public static void Exit()
    {
        ScreenFilter.Shutdown();

        if (_icon != null)
        {
            _icon.Visible = false;
            _icon.Dispose();
        }

        Application.Exit();
    }

    private static string FormatTooltip() =>
        $"RF-DEX  Red Filter  {ScreenFilter.Strength} %{(ScreenFilter.IsActive ? "" : "  [OFF]")}";

    private static Icon LoadIcon()
    {
        var asm = System.Reflection.Assembly.GetExecutingAssembly();
        using var stream = asm.GetManifestResourceStream("RF_DEX.logo.ico")!;
        return new Icon(stream);
    }
}
