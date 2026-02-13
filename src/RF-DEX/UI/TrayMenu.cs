using RF_DEX.Core;
using RF_DEX.Settings;

namespace RF_DEX.UI;

static class TrayMenu
{
    private static ToolStripMenuItem? _strengthLabel;
    private static TrackBar?          _trackBar;

    public static ContextMenuStrip Build(Action onToggle)
    {
        var menu = new ContextMenuStrip();

        menu.Items.Add("RF-DEX  Red Filter").Enabled = false;
        menu.Items.Add(new ToolStripSeparator());

        _strengthLabel = new ToolStripMenuItem($"Strength: {ScreenFilter.Strength} %") { Enabled = false };
        menu.Items.Add(_strengthLabel);

        _trackBar = new TrackBar
        {
            Minimum     = 0,
            Maximum     = 100,
            Value       = ScreenFilter.Strength,
            TickStyle   = TickStyle.None,
            SmallChange = 1,
            LargeChange = 5
        };
        _trackBar.ValueChanged += (_, _) => SetStrength(_trackBar.Value);

        var trackHost = new ToolStripControlHost(_trackBar)
        {
            AutoSize = false,
            Width    = 200,
            Height   = _trackBar.Height
        };
        menu.Items.Add(trackHost);

        menu.Items.Add(new ToolStripSeparator());

        var toggleItem = new ToolStripMenuItem("Toggle On / Off");
        toggleItem.Click += (_, _) =>
        {
            ScreenFilter.Toggle();
            AppSettings.Save();
            onToggle();
        };
        menu.Items.Add(toggleItem);

        menu.Items.Add(new ToolStripSeparator());

        var startupItem = new ToolStripMenuItem("Start with Windows")
        {
            Checked = AppSettings.GetStartWithWindows(),
            CheckOnClick = true
        };
        startupItem.Click += (_, _) => AppSettings.SetStartWithWindows(startupItem.Checked);
        menu.Items.Add(startupItem);

        menu.Items.Add(new ToolStripSeparator());

        var exitItem = new ToolStripMenuItem("Exit");
        exitItem.Click += (_, _) => TrayIcon.Exit();
        menu.Items.Add(exitItem);

        return menu;
    }

    public static void UpdateStrengthLabel()
    {
        if (_strengthLabel != null)
            _strengthLabel.Text = $"Strength: {ScreenFilter.Strength} %";
    }

    private static void SetStrength(int percent)
    {
        ScreenFilter.Apply(percent);
        AppSettings.Save();
        TrayIcon.UpdateText();
        UpdateStrengthLabel();
        if (_trackBar != null && _trackBar.Value != percent)
            _trackBar.Value = percent;
    }
}
