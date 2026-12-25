// Spec Monitor Server Official 0.1
// Entwickler: Fox, mit Unterstützung von KI (Claude)

namespace SpecMonitor.Server;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        var cfg = Config.Load();
        Lang.Init(cfg);   // Deutsch oder Englisch

        // Befehle für den Installer (laufen kurz und beenden sich sofort wieder)
        var li = Array.IndexOf(args, "--set-language");
        if (li >= 0 && li + 1 < args.Length) { Lang.Set(args[li + 1], cfg); return; }   // Sprache aus dem Installer
        if (args.Contains("--set-autostart")) { SystemSetup.EnsureFirewall(); SystemSetup.SetAutostart(true); return; }
        if (args.Contains("--cleanup")) { SystemSetup.SetAutostart(false); SystemSetup.RemoveFirewall(); return; }

        // nur einmal starten
        using var mutex = new Mutex(true, "SpecMonitorServer_SingleInstance", out var first);
        if (!first) return;

        ApplicationConfiguration.Initialize();

        SystemSetup.EnsureFirewall();

        SensorReader reader;
        try { reader = new SensorReader(); }
        catch (Exception ex)
        {
            MessageBox.Show(Lang.T("errSensors", ex.Message), AppInfo.Name,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var server = new WsServer(reader, cfg);
        var discovery = new Discovery();
        try
        {
            server.Start();
            discovery.Start();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Lang.T("errPort", AppInfo.WsPort, ex.Message),
                AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
            reader.Dispose();
            return;
        }

        Application.Run(new TrayApp(server, cfg, reader.DriverMissing));

        discovery.Stop();
        server.Stop();
        reader.Dispose();
    }
}
