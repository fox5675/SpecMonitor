# Spec Monitor Server Official 0.1

PC-Programm, das die Sensoren ausliest und an die Handy-App schickt.
Entwickler: Fox, mit Unterstützung von KI (Claude).

## Bauen

1. In **Visual Studio 2022** muss die Arbeitslast **„.NET-Desktopentwicklung“** installiert sein
   (Visual Studio Installer → Ändern). Damit ist auch das .NET 8 SDK dabei.
2. `SpecMonitor.Server\SpecMonitor.Server.csproj` in Visual Studio öffnen.
3. Visual Studio lädt das Paket **LibreHardwareMonitorLib** automatisch aus NuGet.
4. Oben auf **Release** stellen, dann **Erstellen → Projektmappe erstellen**.
5. Das fertige Programm liegt in
   `SpecMonitor.Server\bin\Release\net8.0-windows\SpecMonitorServer.exe`

## Starten und testen

1. `SpecMonitorServer.exe` starten → Windows fragt nach Adminrechten (ist so gewollt).
2. Unten rechts in der Taskleiste erscheint ein lila Ring. Rechtsklick öffnet das Menü.
3. **Testansicht im Browser** anklicken: Es öffnet sich eine Seite mit allen erkannten
   Komponenten und Werten. Stehen dort deine CPU, Grafikkarte, Laufwerke und Lüfter,
   läuft alles.
4. **Mit Windows starten** anhaken, dann startet der Server ab jetzt von selbst.

Beim ersten Start legt der Server automatisch die Firewall-Freigaben an
(nur fürs eigene Heimnetz).

## Wenn was nicht klappt

- **Fehler beim Erstellen:** Die Fehlerliste aus Visual Studio kopieren und Claude schicken.
- **CPU-Temperatur oder Lüfter fehlen:** Einmal das normale `LibreHardwareMonitor.exe`
  als Admin starten. Falls es einen Treiber installieren möchte, zulassen, dann den
  Spec Monitor Server neu starten.
- **„Port belegt“:** Läuft vielleicht schon ein Spec Monitor Server? Unten rechts nachsehen.

## Dateien

| Datei | Aufgabe |
|---|---|
| `AppInfo.cs` | Version, Entwickler, Ports – **Versionsnummer nur hier ändern** (und in der .csproj) |
| `Program.cs` | Start |
| `SensorReader.cs` | liest Sensoren über LibreHardwareMonitorLib |
| `WsServer.cs` | Verbindung zur App, Koppeln, Werte senden |
| `Discovery.cs` | App findet den PC im Netzwerk |
| `SystemSetup.cs` | Firewall und Autostart |
| `TrayApp.cs` | Symbol und Menü in der Taskleiste |
| `Config.cs` | Einstellungen unter `%AppData%\SpecMonitor\config.json` |
