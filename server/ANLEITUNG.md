# Anleitung: Spec Monitor Server Official 0.1 bauen und testen

Für Einsteiger, Schritt für Schritt. Entwickler: Fox, mit Unterstützung von KI (Claude).

## Schritt 1 – Visual Studio vorbereiten (einmalig)

1. Windows-Startmenü öffnen und **„Visual Studio Installer“** eintippen, starten.
2. Bei **Visual Studio 2022** auf **„Ändern“** klicken.
3. Oben ist der Reiter **„Workloads“** offen. Suche die Kachel **„.NET-Desktopentwicklung“**.
   - Hat sie schon einen Haken: alles gut, Fenster schließen.
   - Kein Haken: anklicken, dann unten rechts **„Ändern“**. Warten, bis die Installation fertig ist.

## Schritt 1b – Treiber PawnIO installieren (einmalig)

Ohne diesen Treiber fehlen CPU-Temperatur, CPU-Takt und die Mainboard-Lüfter.

1. Im Browser **https://pawnio.eu** öffnen.
2. Den Download für Windows herunterladen (Installer, endet auf `.exe`).
3. Installer starten, Adminrechte mit **Ja** bestätigen, durchklicken.
4. **PC neu starten.**

## Schritt 2 – Projekt öffnen

1. **Visual Studio 2022** starten.
2. Im Startfenster rechts **„Projekt oder Projektmappe öffnen“** klicken.
3. Zu diesem Ordner gehen:
   `(Projektordner)\server\SpecMonitor.Server`
4. Die Datei **`SpecMonitor.Server.csproj`** auswählen → **Öffnen**.
5. Rechts erscheint der **Projektmappen-Explorer** mit den Dateien.
   Visual Studio lädt jetzt im Hintergrund das Sensor-Paket aus dem Internet.
   Unten links steht kurz etwas wie „Wiederherstellen…“ – kurz warten.

## Schritt 3 – Bauen

1. Oben in der Werkzeugleiste steht ein Auswahlfeld mit **„Debug“**. Auf **„Release“** umstellen.
2. Im Menü oben **„Erstellen“ → „Projektmappe erstellen“** klicken
   (oder Tastenkürzel **Strg + Umschalt + B**).
3. Unten im Fenster **„Ausgabe“** steht am Ende:
   - **„1 erfolgreich, 0 fehlerhaft“** → geklappt, weiter mit Schritt 4.
   - **Fehler** → Menü **„Ansicht“ → „Fehlerliste“**, in die Liste klicken,
     **Strg + A** und **Strg + C**, dann im Chat bei Claude einfügen.
     Ein Screenshot geht auch.

## Schritt 4 – Starten

1. Im Datei-Explorer zu diesem Ordner gehen:
   `(Projektordner)\server\SpecMonitor.Server\bin\Release\net8.0-windows`
2. **`SpecMonitorServer.exe`** doppelklicken.
3. Windows fragt „Möchten Sie zulassen, dass…“ → **Ja**.
   (Das Programm braucht Adminrechte, um alle Sensoren zu lesen.)
4. Unten rechts erscheint eine Meldung „Spec Monitor läuft“ mit dem Kopplungscode.
5. Unten rechts neben der Uhr ist jetzt ein **lila Ring**. Falls du ihn nicht siehst:
   auf den kleinen Pfeil **^** neben der Uhr klicken, dort ist er versteckt.

## Schritt 5 – Testen

1. **Rechtsklick** auf den lila Ring.
2. **„Testansicht im Browser“** klicken.
3. Es öffnet sich eine Seite voller Text (das ist normal). Darin sollten stehen:
   - **AMD Ryzen 7 7800X3D**
   - **AMD Radeon RX 7900 XT**
   - deine Laufwerke
   - Lüfter (beim Mainboard-Chip)
4. Einen Screenshot davon an Claude schicken.

**Noch nicht** „Mit Windows starten“ anhaken. Das kommt später, wenn das Programm an seinem
endgültigen Platz liegt – sonst startet Windows immer die Testversion aus dem bin-Ordner.

## Beim Schließen von Visual Studio

Fragt Visual Studio, ob es eine **Projektmappe (.sln)** speichern soll: **Ja**, im
vorgeschlagenen Ordner. Beim nächsten Mal kannst du dann einfach die .sln doppelklicken.
