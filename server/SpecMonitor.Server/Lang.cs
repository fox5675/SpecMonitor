using System.Globalization;

namespace SpecMonitor.Server;

/// <summary>
/// Sprachen des Servers: Deutsch und Englisch.
/// Reihenfolge: Einstellung im Tray-Menü → Auswahl im Installer (settings.ini) → Windows-Sprache.
/// </summary>
public static class Lang
{
    public static string Current { get; private set; } = "de";

    private static readonly Dictionary<string, (string de, string en)> S = new()
    {
        ["developer"] = ("Fox, mit Unterstützung von KI (Claude)", "Fox, with help from AI (Claude)"),
        ["noPhone"] = ("Kein Handy verbunden", "No phone connected"),
        ["connected"] = ("Verbunden: {0}", "Connected: {0}"),
        ["pairCode"] = ("Kopplungscode: {0}", "Pairing code: {0}"),
        ["ipAddr"] = ("IP-Adresse: {0}  (klicken = kopieren)", "IP address: {0}  (click = copy)"),
        ["ipNone"] = ("IP-Adresse: nicht gefunden", "IP address: not found"),
        ["ipCopied"] = ("IP-Adresse {0} wurde kopiert.", "IP address {0} was copied."),
        ["newCode"] = ("Neuen Kopplungscode erzeugen", "Generate new pairing code"),
        ["removeDevices"] = ("Gekoppelte Geräte entfernen", "Remove paired devices"),
        ["removeConfirm"] = ("Alle gekoppelten Handys entfernen? Sie müssen danach neu gekoppelt werden.",
                             "Remove all paired phones? They will need to be paired again."),
        ["autostart"] = ("Mit Windows starten", "Start with Windows"),
        ["autostartFail"] = ("Autostart konnte nicht geändert werden.", "Autostart could not be changed."),
        ["testView"] = ("Testansicht im Browser", "Test view in browser"),
        ["language"] = ("Sprache / Language", "Language / Sprache"),
        ["about"] = ("Über", "About"),
        ["exit"] = ("Beenden", "Exit"),
        ["tipNone"] = ("kein Handy", "no phone"),
        ["tipConn"] = ("{0} verbunden", "{0} connected"),
        ["balloonTitle"] = ("Spec Monitor läuft", "Spec Monitor is running"),
        ["balloonText"] = ("Noch kein Handy gekoppelt. Kopplungscode: {0}", "No phone paired yet. Pairing code: {0}"),
        ["codeDialog"] = ("Kopplungscode für die App:\n\n        {0}\n\nDer Code gilt für eine Kopplung.",
                          "Pairing code for the app:\n\n        {0}\n\nThe code is valid for one pairing."),
        ["aboutText"] = ("{0}\nVersion {1}\n\nHerausgeber: {2}\nEntwickler: {3}\n\nLizenz: MIT – siehe Lizenzen.txt im Programmordner",
                         "{0}\nVersion {1}\n\nPublisher: {2}\nDeveloper: {3}\n\nLicense: MIT – see Lizenzen.txt in the program folder"),
        ["driverMenu"] = ("⚠ Treiber PawnIO fehlt – Hilfe", "⚠ PawnIO driver missing – help"),
        ["driverTitle"] = ("FEHLER: PawnIO fehlt", "ERROR: PawnIO missing"),
        ["driverText"] = (
            "Der Treiber \"PawnIO\" wurde nicht gefunden – wurde er deinstalliert?\n\n" +
            "Ohne PawnIO können CPU-Temperatur, CPU-Takt und die Mainboard-Lüfter nicht gelesen werden.\n\n" +
            "1. Webseite öffnen und PawnIO herunterladen und installieren\n" +
            "2. PC neu starten\n" +
            "3. Spec Monitor Server wieder starten\n\n" +
            "Webseite pawnio.eu jetzt öffnen?",
            "The driver \"PawnIO\" was not found – was it uninstalled?\n\n" +
            "Without PawnIO, CPU temperature, CPU clock and motherboard fans cannot be read.\n\n" +
            "1. Open the website, download and install PawnIO\n" +
            "2. Restart the PC\n" +
            "3. Start Spec Monitor Server again\n\n" +
            "Open pawnio.eu now?"),
        ["repair"] = ("Verbindung reparieren", "Repair connection"),
        ["repairOk"] = ("Die Firewall-Freigaben wurden neu angelegt.\n\nVerbindet sich das Handy trotzdem nicht, hilft oft ein Neustart des PCs.",
                        "The firewall rules have been recreated.\n\nIf the phone still can't connect, restarting the PC often helps."),
        ["repairFail"] = ("Die Firewall-Freigaben konnten nicht angelegt werden.", "The firewall rules could not be created."),
        ["errSensors"] = ("Sensoren konnten nicht gelesen werden:\n{0}", "Sensors could not be read:\n{0}"),
        ["errPort"] = ("Server konnte nicht starten (Port {0} belegt?):\n{1}", "Server could not start (port {0} in use?):\n{1}"),
    };

    public static void Init(Config cfg)
    {
        var l = cfg.Language;
        if (string.IsNullOrEmpty(l)) l = ReadInstallerLanguage();
        if (string.IsNullOrEmpty(l)) l = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        Current = l == "de" ? "de" : "en";
    }

    public static void Set(string lang, Config cfg)
    {
        Current = lang == "de" ? "de" : "en";
        cfg.Language = Current;
        cfg.Save();
    }

    /// <summary>Der Installer schreibt die gewählte Sprache in settings.ini neben die exe.</summary>
    private static string? ReadInstallerLanguage()
    {
        try
        {
            var p = Path.Combine(AppContext.BaseDirectory, "settings.ini");
            if (!File.Exists(p)) return null;
            foreach (var line in File.ReadAllLines(p))
            {
                var t = line.Trim();
                if (t.StartsWith("Language=", StringComparison.OrdinalIgnoreCase))
                    return t[9..].Trim().ToLowerInvariant();
            }
        }
        catch { }
        return null;
    }

    public static string T(string key, params object[] args)
    {
        if (!S.TryGetValue(key, out var v)) return key;
        var s = Current == "en" ? v.en : v.de;
        return args.Length > 0 ? string.Format(s, args) : s;
    }
}
