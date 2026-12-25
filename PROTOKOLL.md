# Spec Monitor – Protokoll v2

Gilt für Server und App **Official 0.1** (Protokoll 2). Änderung gegenüber Protokoll 1: Eckdaten (`specs`) haben sprachneutrale Schlüssel, die Hardware-Liste enthält `language`.

## Ports

| Port | Art | Zweck |
|---|---|---|
| 48800 | TCP | WebSocket `ws://PC:48800/ws` und HTTP |
| 48801 | UDP | PC im Netzwerk finden |

## 1. PC finden

App schickt per UDP-Broadcast den Text `SPECMON_DISCOVER` an Port 48801.
Der Server antwortet:

```json
{ "app": "specmonitor", "pc": "FOX-PC", "port": 48800, "version": "1.0", "protocol": 2 }
```

## 2. Verbinden und anmelden

App öffnet `ws://<IP>:48800/ws` und meldet sich innerhalb von 15 Sekunden an.

**Schon gekoppelt:**
```json
{ "type": "hello", "token": "<gespeicherter Token>" }
```

**Erstes Mal koppeln** (Code steht im Tray-Menü am PC):
```json
{ "type": "pair", "code": "123456", "device": "Motorola g84" }
```
Antwort bei Erfolg – Token in der App speichern:
```json
{ "type": "paired", "token": "A1B2…" }
```

Fehler:
```json
{ "type": "error", "code": "unpaired" }   // Token unbekannt -> neu koppeln
{ "type": "error", "code": "badcode" }    // falscher Kopplungscode
```

Sicherheit: Jeder Kopplungscode gilt nur einmal. Nach 5 falschen Versuchen wird die
Verbindung getrennt, nach 10 falschen Versuchen insgesamt gibt es einen neuen Code.

## 3. Hardware-Liste (einmal nach der Anmeldung)

```json
{
  "type": "inventory", "protocol": 2, "serverVersion": "1.0",
  "publisher": "Fox-Tech", "developer": "Fox, mit Unterstützung von KI (Claude)", "pc": "FOX-PC",
  "hardware": [
    {
      "id": "/amdcpu/0", "name": "AMD Ryzen 7 7800X3D", "kind": "cpu", "parent": null,
      "specs": { "cores": "8", "threads": "16", "baseClock": "4201 MHz", "socket": "AM5", "l3": "96 MB" },
      "sensors": [ { "id": "/amdcpu/0/load/0", "name": "CPU Total", "type": "load", "unit": "%" } ]
    }
  ]
}
```

`kind`: `cpu`, `gpu`, `ram` (gesamt), `vmem` (virtuell), `dimm` (einzelner Riegel), `drive`, `board`, `chip` (Super-I/O, Lüfter), `nic`, `cooler`, `psu`, `other`
`specs`: Eckdaten aus Windows mit sprachneutralen Schlüsseln (die App übersetzt sie):
`cores`, `threads`, `baseClock`, `socket`, `l3` (CPU) · `vram`, `driver` (GPU) · `size`, `modules`, `speed` (RAM) ·
`type` (`nvme`/`ssd`/`hdd`/`drive`), `capacity`, `letter` (Laufwerke). Fehlt etwas, ist der Eintrag nicht da.

`language`: Sprache des Servers (`de` oder `en`).

`user`: Windows-Benutzername, z. B. für die Anzeige im Terminal-Theme.

`type`: `temp`, `load`, `clock`, `power`, `volt`, `current`, `fan`, `control`, `level`, `data`, `rate`, `freq`, `other`

Die App kann die Liste jederzeit neu anfordern: `{ "type": "inventory" }`

## 4. Werte (jede Sekunde)

```json
{ "type": "values", "t": 1797756029000, "v": { "/amdcpu/0/load/0": 12.5, "/amdcpu/0/temperature/2": 59.0 } }
```

`null` = Sensor liefert gerade keinen Wert.

## 5. Sonstiges

- `{ "type": "ping" }` → `{ "type": "pong" }`
- `GET /api/info` → Name, Version, PC-Name (öffentlich, keine Sensordaten)
- `GET /api/snapshot` → Hardware-Liste + Werte, **nur am PC selbst** (zum Testen)


## Ausgabe (edition) – ab Official 0.1

Die offizielle App verbindet sich **nur** mit dem offiziellen Server und umgekehrt.

- Die App schickt bei `hello` und `pair` zusätzlich `"edition": "official"`.
  Fehlt das Feld oder ist es anders (z. B. alte Demo-App v1.x), antwortet der Server mit
  `{"type":"error","code":"edition"}` und trennt die Verbindung.
- Der Server schickt `edition` in der Hardware-Liste (`inventory`), in der Antwort auf die Netzwerksuche
  und in `/api/info`. Fehlt es (alter Demo-Server), zeigt die App den Server bei der Suche nicht an,
  verwirft eine Kopplung und meldet „Diese Versionen passen nicht zusammen“.
