using System.Drawing.Drawing2D;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace SpecMonitor.Server;

/// <summary>Das Symbol unten rechts in der Taskleiste mit Menü (Deutsch/Englisch).</summary>
public sealed class TrayApp : ApplicationContext
{
    private readonly NotifyIcon _icon;
    private readonly WsServer _server;
    private readonly Config _cfg;
    private readonly bool _driverMissing;
    private readonly SynchronizationContext? _ui;
    private ContextMenuStrip _menu = new();
    private ToolStripMenuItem _status = new(), _code = new(), _ip = new(), _autostart = new();

    public TrayApp(WsServer server, Config cfg, bool driverMissing)
    {
        _server = server;
        _cfg = cfg;
        _driverMissing = driverMissing;

        _icon = new NotifyIcon { Icon = MakeIcon(), Visible = true };
        _icon.DoubleClick += (_, _) => ShowCode();
        BuildMenu();

        _ui = SynchronizationContext.Current;
        _server.ClientsChanged += () => _ui?.Post(_ => Refresh(), null);

        // Fehlt PawnIO (z. B. nachträglich deinstalliert), schlägt der Server sofort beim Start Alarm
        if (_driverMissing) ShowDriverHelp();
        else if (_cfg.Devices.Count == 0)
            _icon.ShowBalloonTip(8000, Lang.T("balloonTitle"), Lang.T("balloonText", _server.PairCode), ToolTipIcon.Info);
    }

    /// <summary>Menü (neu) aufbauen – auch nach einem Sprachwechsel.</summary>
    private void BuildMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add(new ToolStripMenuItem($"{AppInfo.Name} – {AppInfo.Version}") { Enabled = false });
        _status = new ToolStripMenuItem { Enabled = false };
        menu.Items.Add(_status);
        if (_driverMissing)
            menu.Items.Add(Lang.T("driverMenu"), null, (_, _) => ShowDriverHelp());
        menu.Items.Add(new ToolStripSeparator());

        _code = new ToolStripMenuItem();
        _code.Click += (_, _) => ShowCode();
        menu.Items.Add(_code);
        _ip = new ToolStripMenuItem();
        _ip.Click += (_, _) =>
        {
            var ip = LocalIps().FirstOrDefault();
            if (ip == null) return;
            Clipboard.SetText(ip);
            MessageBox.Show(Lang.T("ipCopied", ip), AppInfo.Name);
        };
        menu.Items.Add(_ip);
        menu.Items.Add(Lang.T("newCode"), null, (_, _) => { _server.NewPairCode(); Refresh(); ShowCode(); });
        menu.Items.Add(Lang.T("removeDevices"), null, (_, _) => RemoveDevices());
        menu.Items.Add(Lang.T("repair"), null, (_, _) => RepairConnection());
        menu.Items.Add(new ToolStripSeparator());

        _autostart = new ToolStripMenuItem(Lang.T("autostart")) { Checked = SystemSetup.IsAutostartEnabled() };
        _autostart.Click += (_, _) => ToggleAutostart();
        menu.Items.Add(_autostart);

        var lang = new ToolStripMenuItem(Lang.T("language"));
        lang.DropDownItems.Add(new ToolStripMenuItem("Deutsch", null, (_, _) => ChangeLanguage("de")) { Checked = Lang.Current == "de" });
        lang.DropDownItems.Add(new ToolStripMenuItem("English", null, (_, _) => ChangeLanguage("en")) { Checked = Lang.Current == "en" });
        menu.Items.Add(lang);

        menu.Items.Add(Lang.T("testView"), null, (_, _) => OpenUrl($"http://localhost:{AppInfo.WsPort}/api/snapshot"));
        menu.Items.Add(Lang.T("about"), null, (_, _) => ShowAbout());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Lang.T("exit"), null, (_, _) => ExitThread());
        menu.Opening += (_, _) => Refresh();

        var old = _menu;
        _menu = menu;
        _icon.ContextMenuStrip = menu;
        old.Dispose();
        Refresh();
    }

    private void ChangeLanguage(string lang)
    {
        Lang.Set(lang, _cfg);
        BuildMenu();
    }

    private void Refresh()
    {
        var n = _server.ConnectedCount;
        _status.Text = n == 0 ? Lang.T("noPhone") : Lang.T("connected", string.Join(", ", _server.ConnectedNames));
        _code.Text = Lang.T("pairCode", _server.PairCode);
        var ips = LocalIps().ToList();
        _ip.Text = ips.Count == 0 ? Lang.T("ipNone") : Lang.T("ipAddr", string.Join(", ", ips));
        var tip = $"Spec Monitor {AppInfo.Version} – {(n == 0 ? Lang.T("tipNone") : Lang.T("tipConn", n))}";
        _icon.Text = tip.Length > 63 ? tip[..63] : tip;
    }

    /// <summary>IPv4-Adressen im Heimnetz (Netzwerkkarten mit Gateway, keine VPN/virtuellen Adapter).</summary>
    private static IEnumerable<string> LocalIps()
    {
        try
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up
                            && n.NetworkInterfaceType is NetworkInterfaceType.Ethernet or NetworkInterfaceType.Wireless80211
                            && n.GetIPProperties().GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork))
                .SelectMany(n => n.GetIPProperties().UnicastAddresses)
                .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                .Select(a => a.Address.ToString())
                .Distinct().ToList();
        }
        catch { return Array.Empty<string>(); }
    }

    private void ShowCode() =>
        MessageBox.Show(Lang.T("codeDialog", _server.PairCode), AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void RemoveDevices()
    {
        if (MessageBox.Show(Lang.T("removeConfirm"), AppInfo.Name, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            _cfg.ClearDevices();
    }

    private static void RepairConnection()
    {
        var ok = SystemSetup.EnsureFirewall();
        MessageBox.Show(Lang.T(ok ? "repairOk" : "repairFail"), AppInfo.Name, MessageBoxButtons.OK,
            ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private void ToggleAutostart()
    {
        var want = !_autostart.Checked;
        if (SystemSetup.SetAutostart(want)) _autostart.Checked = want;
        else MessageBox.Show(Lang.T("autostartFail"), AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static void ShowDriverHelp()
    {
        var r = MessageBox.Show(Lang.T("driverText"), AppInfo.Name + " – " + Lang.T("driverTitle"),
            MessageBoxButtons.YesNo, MessageBoxIcon.Error);
        if (r == DialogResult.Yes) OpenUrl(AppInfo.PawnIOUrl);   // nur die fest eingebaute offizielle Adresse
    }

    private static void ShowAbout() =>
        MessageBox.Show(Lang.T("aboutText", AppInfo.Name, AppInfo.Version, AppInfo.Publisher, AppInfo.Developer),
            Lang.T("about"), MessageBoxButtons.OK, MessageBoxIcon.Information);

    private static void OpenUrl(string url)
    {
        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
    }

    /// <summary>Lila Ring als Tray-Symbol, passend zum Dashboard.</summary>
    private static Icon MakeIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var track = new Pen(Color.FromArgb(60, 60, 75), 5);
            using var bar = new Pen(Color.FromArgb(155, 92, 255), 5) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(track, 4, 4, 24, 24, 135, 270);
            g.DrawArc(bar, 4, 4, 24, 24, 135, 190);
        }
        return Icon.FromHandle(bmp.GetHicon());
    }

    protected override void ExitThreadCore()
    {
        _icon.Visible = false;
        _icon.Dispose();
        base.ExitThreadCore();
    }
}
