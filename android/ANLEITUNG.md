# Anleitung: Spec Monitor App Official 0.1 aufs Handy bringen

Für Einsteiger, Schritt für Schritt. Entwickler: Fox, mit Unterstützung von KI (Claude).

## Vorher

- Android Studio ist installiert.
- Am Handy ist **USB-Debugging** an (Einstellungen → System → Entwickleroptionen).
- Am PC läuft der **Spec Monitor Server** (lila Ring unten rechts).
- Handy und PC sind im **selben WLAN / Heimnetz**.

## Schritt 1 – Projekt öffnen

1. Android Studio starten.
2. Im Fenster „Welcome to Android Studio“ auf **„Open“** klicken.
3. Diesen Ordner auswählen (den Ordner, nicht eine Datei darin):
   `(Projektordner)\android\SpecMonitor`
4. **OK** klicken.
5. Fragt es „Trust and Open Project?“ → **„Trust Project“**.
6. Unten rechts läuft jetzt ein Fortschrittsbalken („Gradle sync“). Beim ersten Mal lädt
   Android Studio einiges herunter – **warten, bis er weg ist** (kann ein paar Minuten dauern).
   - Erscheinen rote Fehlermeldungen oder ein Fenster zum „Upgrade“: Screenshot an Claude schicken.

## Schritt 2 – Handy anschließen

1. Handy per USB-Kabel an den PC stecken.
2. Am Handy erscheint **„USB-Debugging zulassen?“** → Haken bei **„Immer von diesem Computer zulassen“** → **OK**.
   - Kommt die Frage nicht: Benachrichtigungsleiste am Handy runterziehen, auf die USB-Meldung tippen
     und **„Dateiübertragung“** wählen.
3. In Android Studio oben in der Werkzeugleiste steht jetzt im Geräte-Auswahlfeld dein Handy
   (z. B. „motorola moto g84 5G“). Falls dort etwas anderes steht: draufklicken und das Handy auswählen.

## Schritt 3 – App installieren

1. Daneben auf den **grünen Play-Knopf ▶** („Run 'app'“) klicken.
2. Android Studio baut die App und installiert sie. Unten läuft ein Balken – warten.
3. Die App startet von selbst auf dem Handy, im Querformat und Vollbild.

## Schritt 4 – Mit dem PC koppeln

1. In der App erscheint **„Gefundene PCs“** mit deinem PC (z. B. MEIN-PC) → antippen.
   - Kein PC gefunden? Am PC die IP herausfinden (Eingabeaufforderung → `ipconfig` → „IPv4-Adresse“)
     und unten in das Feld eintippen → **Weiter**.
2. Am PC: **Rechtsklick auf den lila Ring** → dort steht der **Kopplungscode** (6 Ziffern).
3. Den Code in der App eintippen → **Koppeln**.
4. Fertig – die Anzeige erscheint.

## Bedienung

- **CPU- oder GPU-Ring antippen** → Detailseite. **Laufwerk antippen** → Laufwerk-Details.
- **Zahnrad ⚙ oben rechts** → Einstellungen (Hintergrundbild, Akzentfarbe, Helligkeit, Uhr bei PC aus,
  Lüfter, Autostart, Über).
- **Zurück-Taste / Wischgeste** → zurück.
- Ist der PC aus, zeigt die App eine gedimmte Uhr und verbindet sich von selbst wieder, sobald der PC läuft.

## Autostart nach dem Einschalten des Handys

Einstellungen → Autostart → **An**. Android verlangt dafür die Erlaubnis
„Über anderen Apps einblenden“: auf **Erlauben** tippen, den Schalter für Spec Monitor
einschalten, zurück.

## APK-Datei bauen (zum Weitergeben / Installieren ohne Kabel)

1. In Android Studio oben im Menü **Build** öffnen.
2. **„Build App Bundle(s) / APK(s)“ → „Build APK(s)“** klicken
   (bei neueren Versionen heißt es **„Generate App Bundles or APKs“ → „Generate APKs“**).
3. Unten rechts erscheint „APK(s) generated successfully“ → auf **„locate“** klicken.
4. Die Datei **`SpecMonitor_Official_0.1-debug.apk`** ist die App. Zum Installieren aufs Handy kopieren und dort antippen
   (Android fragt einmal, ob Installationen aus dieser Quelle erlaubt sind → erlauben).

Hinweis: Das ist eine Test-APK. Für GitHub (v2.0) bauen wir später eine signierte Version.
