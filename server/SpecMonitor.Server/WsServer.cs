using System.Collections.Concurrent;
using System.Net;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace SpecMonitor.Server;

/// <summary>
/// WebSocket-Server für die App (ws://PC:48800/ws) plus kleine HTTP-Endpunkte.
/// Ablauf siehe PROTOKOLL.md.
/// </summary>
public sealed class WsServer
{
    private sealed class Client
    {
        public required WebSocket Ws { get; init; }
        public bool Authed { get; set; }
        public string Name { get; set; } = "";
        public SemaphoreSlim SendLock { get; } = new(1, 1);
    }

    private readonly HttpListener _listener = new();
    private readonly SensorReader _reader;
    private readonly Config _cfg;
    private readonly ConcurrentDictionary<Guid, Client> _clients = new();
    private readonly CancellationTokenSource _cts = new();
    private int _wrongCodes;

    public string PairCode { get; private set; } = NewCode();
    public event Action? ClientsChanged;
    public int ConnectedCount => _clients.Values.Count(c => c.Authed);
    public IEnumerable<string> ConnectedNames => _clients.Values.Where(c => c.Authed).Select(c => c.Name);

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // ü statt \u00FC
    };

    public WsServer(SensorReader reader, Config cfg)
    {
        _reader = reader;
        _cfg = cfg;
        _listener.Prefixes.Add($"http://+:{AppInfo.WsPort}/");
    }

    public void Start()
    {
        _listener.Start();
        _ = AcceptLoop();
        _ = BroadcastLoop();
    }

    public void Stop()
    {
        _cts.Cancel();
        try { _listener.Stop(); } catch { }
    }

    private static string NewCode() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

    public void NewPairCode() => PairCode = NewCode();

    // ---------------------------------------------------------------- HTTP

    private async Task AcceptLoop()
    {
        while (!_cts.IsCancellationRequested)
        {
            HttpListenerContext ctx;
            try { ctx = await _listener.GetContextAsync(); }
            catch { break; }
            _ = Handle(ctx);
        }
    }

    private async Task Handle(HttpListenerContext ctx)
    {
        try
        {
            var path = ctx.Request.Url?.AbsolutePath ?? "/";
            if (path == "/ws" && ctx.Request.IsWebSocketRequest)
            {
                var wsCtx = await ctx.AcceptWebSocketAsync(null);
                await RunClient(wsCtx.WebSocket);
                return;
            }
            if (path == "/api/info")
            {
                // öffentlich, enthält keine Sensordaten
                await WriteJson(ctx.Response, new
                {
                    app = "specmonitor", name = AppInfo.Name, version = AppInfo.Version,
                    protocol = AppInfo.ProtocolVersion, edition = AppInfo.Edition, pc = Environment.MachineName, developer = AppInfo.Developer
                });
                return;
            }
            if (path == "/api/snapshot" && IPAddress.IsLoopback(ctx.Request.RemoteEndPoint.Address))
            {
                // nur am PC selbst abrufbar – zum Testen im Browser
                _reader.Update();
                await WriteJson(ctx.Response, new { inventory = _reader.Inventory(), values = _reader.Values() });
                return;
            }
            if (path == "/api/debug" && IPAddress.IsLoopback(ctx.Request.RemoteEndPoint.Address))
            {
                // nur am PC selbst – zur Fehlersuche
                await WriteJson(ctx.Response, new { disks = Specs.DiskDebug() });
                return;
            }
            ctx.Response.StatusCode = 404;
            ctx.Response.Close();
        }
        catch
        {
            try { ctx.Response.Abort(); } catch { }
        }
    }

    private static async Task WriteJson(HttpListenerResponse res, object data)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(data, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        res.ContentType = "application/json; charset=utf-8";
        res.ContentLength64 = bytes.Length;
        await res.OutputStream.WriteAsync(bytes);
        res.Close();
    }

    // ---------------------------------------------------------------- WebSocket

    private async Task RunClient(WebSocket ws)
    {
        var id = Guid.NewGuid();
        var c = new Client { Ws = ws };
        _clients[id] = c;
        var wrongHere = 0;
        var buffer = new byte[64 * 1024];

        // Wer sich nicht innerhalb von 15 s anmeldet, fliegt raus
        _ = Task.Delay(15000).ContinueWith(async _ =>
        {
            if (!c.Authed && ws.State == WebSocketState.Open)
                try { await ws.CloseAsync(WebSocketCloseStatus.PolicyViolation, "timeout", CancellationToken.None); } catch { }
        });

        try
        {
            while (ws.State == WebSocketState.Open && !_cts.IsCancellationRequested)
            {
                var msg = await Receive(ws, buffer);
                if (msg == null) break;

                JsonElement root;
                try { root = JsonDocument.Parse(msg).RootElement; } catch { continue; }
                var type = root.TryGetProperty("type", out var t) ? t.GetString() : null;

                // Nur die offizielle App darf sich anmelden oder koppeln (Demo-Apps schicken kein Kennzeichen)
                if ((type == "hello" || type == "pair") &&
                    !(root.TryGetProperty("edition", out var ed) && ed.ValueKind == JsonValueKind.String && ed.GetString() == AppInfo.Edition))
                {
                    await Send(c, new { type = "error", code = "edition", edition = AppInfo.Edition });
                    await Task.Delay(300);
                    goto close;
                }

                switch (type)
                {
                    case "hello":
                    {
                        var token = root.TryGetProperty("token", out var tk) ? tk.GetString() : null;
                        var dev = _cfg.FindByToken(token);
                        if (dev == null) { await Send(c, new { type = "error", code = "unpaired" }); break; }
                        c.Authed = true; c.Name = dev.Name;
                        ClientsChanged?.Invoke();
                        await Send(c, _reader.Inventory());
                        break;
                    }
                    case "pair":
                    {
                        var code = root.TryGetProperty("code", out var cd) ? cd.GetString() : null;
                        var device = root.TryGetProperty("device", out var dv) ? dv.GetString() ?? "Handy" : "Handy";
                        if (code != PairCode)
                        {
                            await Task.Delay(1000); // bremst Durchprobieren
                            await Send(c, new { type = "error", code = "badcode" });
                            if (Interlocked.Increment(ref _wrongCodes) >= 10) { NewPairCode(); _wrongCodes = 0; }
                            if (++wrongHere >= 5) goto close;
                            break;
                        }
                        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
                        _cfg.AddDevice(new PairedDevice { Name = device, Token = token, PairedAt = DateTime.Now });
                        NewPairCode(); // jeder Code gilt nur einmal
                        c.Authed = true; c.Name = device;
                        ClientsChanged?.Invoke();
                        await Send(c, new { type = "paired", token });
                        await Send(c, _reader.Inventory());
                        break;
                    }
                    case "inventory":
                        if (c.Authed) await Send(c, _reader.Inventory());
                        break;
                    case "ping":
                        await Send(c, new { type = "pong" });
                        break;
                }
            }
            close:
            if (ws.State == WebSocketState.Open)
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "bye", CancellationToken.None);
        }
        catch { /* Verbindung weg */ }
        finally
        {
            _clients.TryRemove(id, out _);
            ws.Dispose();
            ClientsChanged?.Invoke();
        }
    }

    private static async Task<string?> Receive(WebSocket ws, byte[] buffer)
    {
        using var ms = new MemoryStream();
        while (true)
        {
            var r = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            if (r.MessageType == WebSocketMessageType.Close) return null;
            ms.Write(buffer, 0, r.Count);
            if (ms.Length > 256 * 1024) return null; // zu groß -> abbrechen
            if (r.EndOfMessage) break;
        }
        return Encoding.UTF8.GetString(ms.ToArray());
    }

    private static Task Send(Client c, object data) => SendRaw(c, JsonSerializer.Serialize(data, Json));

    private static async Task SendRaw(Client c, string json)
    {
        await c.SendLock.WaitAsync();
        try
        {
            if (c.Ws.State == WebSocketState.Open)
                await c.Ws.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(json)), WebSocketMessageType.Text, true, CancellationToken.None);
        }
        finally { c.SendLock.Release(); }
    }

    // ---------------------------------------------------------------- Werte senden

    private async Task BroadcastLoop()
    {
        while (!_cts.IsCancellationRequested)
        {
            try
            {
                var targets = _clients.Values.Where(c => c.Authed).ToList();
                if (targets.Count > 0)
                {
                    _reader.Update();
                    var json = JsonSerializer.Serialize(_reader.Values(), Json);
                    await Task.WhenAll(targets.Select(async c =>
                    {
                        try { await SendRaw(c, json); }
                        catch { try { c.Ws.Abort(); } catch { } }
                    }));
                }
            }
            catch { /* nie abstürzen */ }
            await Task.Delay(Math.Max(250, _cfg.IntervalMs));
        }
    }
}
