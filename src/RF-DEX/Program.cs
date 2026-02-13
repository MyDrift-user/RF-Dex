using RF_DEX.Core;
using RF_DEX.Settings;
using RF_DEX.UI;

namespace RF_DEX;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var (savedStrength, savedActive) = AppSettings.Load();
        ScreenFilter.Apply(savedStrength);
        if (!savedActive) ScreenFilter.Reset();

        TrayIcon.Initialise();

        Application.ApplicationExit += (_, _) => ScreenFilter.Shutdown();
        Application.Run();
    }
}
