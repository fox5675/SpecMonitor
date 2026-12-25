using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace SpecMonitor.Server;

/// <summary>
/// Antwortet auf die Suche der App im Netzwerk.
/// App schickt per UDP-Broadcast "SPECMON_DISCOVER" an Port 48801,
/// der Server antwortet mit seinem Namen und Port.
/// </summary>
public sealed class Discovery
{
    private UdpClient? _udp;
    private readonly CancellationTokenSource _cts = new();

    public void Start()
    {
        _udp = new UdpClient(new IPEndPoint(IPAddress.Any, AppInfo.DiscoveryPort)) { EnableBroadcast = true };
        _ = Loop();
    }

    public void Stop()
    {
        _cts.Cancel();
        _udp?.Close();
    }

    private async Task Loop()
    {
        var answer = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new
        {
            app = "specmonitor",
            pc = Environment.MachineName,
            port = AppInfo.WsPort,
            version = AppInfo.Version,
            edition = AppInfo.Edition,
            protocol = AppInfo.ProtocolVersion
        }));

        while (!_cts.IsCancellationRequested && _udp != null)
        {
            try
            {
                var r = await _udp.ReceiveAsync(_cts.Token);
                if (Encoding.UTF8.GetString(r.Buffer).Trim() == "SPECMON_DISCOVER")
                    await _udp.SendAsync(answer, answer.Length, r.RemoteEndPoint);
            }
            catch (OperationCanceledException) { break; }
            catch { /* einzelne kaputte Pakete ignorieren */ }
        }
    }
}
