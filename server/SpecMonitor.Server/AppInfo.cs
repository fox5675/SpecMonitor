namespace SpecMonitor.Server;

/// <summary>
/// Zentrale Infos zur Version. Hier – und nur hier – wird die Versionsnummer gepflegt
/// (plus &lt;Version&gt; in der .csproj). Wichtig für die spätere Update-Funktion.
/// </summary>
public static class AppInfo
{
    public const string Name = "Spec Monitor Server";
    public const string Version = "Official 0.1";   // offizielle Versionen: "Official x.y" – alles davor (v1.x) waren Demos

    /// <summary>
    /// Kennzeichen der Ausgabe. Der offizielle Server verbindet sich nur mit der offiziellen App und umgekehrt.
    /// Demo-Versionen (v1.x) schicken dieses Kennzeichen nicht und werden abgewiesen.
    /// </summary>
    public const string Edition = "official";

    /// <summary>Offizielle PawnIO-Webseite – fest eingebaut, nicht änderbar.</summary>
    public const string PawnIOUrl = "https://pawnio.eu";
    public const string Publisher = "Fox-Tech";
    public static string Developer => Lang.T("developer");

    /// <summary>Version des Protokolls zwischen Server und App (siehe PROTOKOLL.md).</summary>
    public const int ProtocolVersion = 2;   // v2 (ab 1.4): Eckdaten mit sprachneutralen Schlüsseln

    public const int WsPort = 48800;          // TCP: WebSocket + HTTP
    public const int DiscoveryPort = 48801;   // UDP: App sucht den PC im Netzwerk

    public const string TaskName = "SpecMonitorServer";   // gleicher Name wie bei den Demos: der offizielle Installer entfernt die Demo vorher
}
