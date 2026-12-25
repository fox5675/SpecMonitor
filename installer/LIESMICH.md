# Installer bauen – Spec Monitor Server Official 0.1

Entwickler: Fox, mit Unterstützung von KI (Claude).

## Einmalig vorbereiten

1. **Inno Setup 6** installieren: https://jrsoftware.org/isdl.php → „innosetup-6.x.x.exe“ herunterladen,
   installieren, alles auf Standard lassen.
2. **PawnIO wird NICHT mehr eingepackt.** Es muss nichts in diesen Ordner gelegt werden.
   Falls von früher noch eine `PawnIO_setup.exe` hier liegt: einfach löschen, sie wird nicht benutzt.

## Bauen

1. **`build_installer.bat`** doppelklicken.
2. Ein schwarzes Fenster baut alles (beim ersten Mal lädt es .NET-Dateien herunter, kurz warten).
3. Am Ende öffnet sich der Ordner **`Official 0.1\Setup`** mit **`SpecMonitorServer_Setup_Official_0.1.exe`**.

## Was der Installer macht (der Reihe nach)

1. **Sprache:** Englisch ist vorausgewählt, Deutsch kann man im Auswahlfeld wählen.
2. **Lizenz:** „Ich akzeptiere“ ist gesperrt, bis man **ganz nach unten gescrollt** hat. Ablehnen bzw. Abbrechen geht immer.
3. **PawnIO-Prüfung:**
   - PawnIO schon da → geht ohne Halt weiter.
   - PawnIO fehlt → Fehlermeldung „PawnIO jetzt installieren? Ja / Nein“.
     - **Ja** öffnet die offizielle Seite **pawnio.eu** (fest eingebaut). Das Setup wartet, prüft alle 2 Sekunden und hat einen Knopf **„Neu scannen“**. Sobald PawnIO erkannt ist, geht es automatisch weiter.
     - **Nein** beendet das Setup – **es wird nichts installiert**.
   - Ohne PawnIO gibt es keinen Weg weiter. Auch stilles Installieren (`/SILENT`) ist gesperrt.
4. **Alte Demo-Version** (v1.x) gefunden → Nachfrage, ob sie entfernt werden soll. Nein = Abbruch, nichts installiert.
5. **Erst jetzt** wird Spec Monitor installiert:
   - nach `C:\Programme\Spec Monitor` – .NET ist eingebaut, nichts extra nötig
   - `Lizenzen.txt` (Deutsch + Englisch) liegt im Programmordner
   - Startmenü-Eintrag, auf Wunsch Desktop-Verknüpfung
   - Haken „Mit Windows starten“ (Autostart über die Aufgabenplanung)
   - Firewall-Freigabe nur fürs Heimnetz (die Firewall bleibt an)
   - bei einem Update wird der laufende Server vorher beendet
   - Deinstallation (Windows-Einstellungen → Apps) entfernt auch Autostart und Firewall-Regeln

## Lizenzdateien in diesem Ordner

- `License_en.txt` – Lizenzseite im Installer (Englisch)
- `Lizenz_de.txt` – Lizenzseite im Installer (Deutsch)
- `Lizenzen.txt` – beide zusammen, wird in den Programmordner kopiert
