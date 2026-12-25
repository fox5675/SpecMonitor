using LibreHardwareMonitor.Hardware;

namespace SpecMonitor.Server;

/// <summary>Liest alle Sensoren über LibreHardwareMonitorLib aus.</summary>
public sealed class SensorReader : IDisposable
{
    private readonly Computer _pc;
    private readonly object _lock = new();

    public SensorReader()
    {
        _pc = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsMotherboardEnabled = true,
            IsStorageEnabled = true,
            IsNetworkEnabled = true,
            IsControllerEnabled = true,
            IsPsuEnabled = true
        };
        _pc.Open();
        Update();
    }

    public void Update()
    {
        lock (_lock)
            foreach (var h in _pc.Hardware) UpdateHw(h);
    }

    private static void UpdateHw(IHardware h)
    {
        h.Update();
        foreach (var sub in h.SubHardware) UpdateHw(sub);
    }

    /// <summary>Alle Hardware inkl. Unter-Hardware (z. B. Super-I/O-Chip auf dem Mainboard).</summary>
    private static IEnumerable<(IHardware hw, string? parent)> All(IEnumerable<IHardware> list, string? parent = null)
    {
        foreach (var h in list)
        {
            yield return (h, parent);
            foreach (var x in All(h.SubHardware, h.Identifier.ToString())) yield return x;
        }
    }

    /// <summary>
    /// true, wenn der Treiber PawnIO fehlt: dann gibt es keinen Mainboard-Chip
    /// und die CPU-Temperatur bleibt 0.
    /// </summary>
    public bool DriverMissing
    {
        get
        {
            lock (_lock)
            {
                var hasChip = All(_pc.Hardware).Any(x => x.hw.HardwareType == HardwareType.SuperIO);
                var cpuTempOk = _pc.Hardware.Where(h => h.HardwareType == HardwareType.Cpu)
                    .SelectMany(h => h.Sensors)
                    .Any(s => s.SensorType == SensorType.Temperature && s.Value is float f && f > 0);
                return !hasChip && !cpuTempOk;
            }
        }
    }

    /// <summary>Hardware-Liste: wird einmal beim Verbinden geschickt.</summary>
    public object Inventory()
    {
        lock (_lock)
        {
            return new
            {
                type = "inventory",
                protocol = AppInfo.ProtocolVersion,
                serverVersion = AppInfo.Version,
                edition = AppInfo.Edition,       // nur "official" passt zur offiziellen App
                publisher = AppInfo.Publisher,
                developer = AppInfo.Developer,
                language = Lang.Current,
                pc = Environment.MachineName,
                user = Environment.UserName,   // Windows-Benutzername (für das Terminal-Theme)
                hardware = All(_pc.Hardware).Select(x => new
                {
                    id = x.hw.Identifier.ToString(),
                    name = Specs.CleanName(x.hw.Name),
                    kind = Kind(x.hw),
                    specs = Specs.For(x.hw),
                    parent = x.parent,
                    sensors = x.hw.Sensors.Select(s => new
                    {
                        id = s.Identifier.ToString(),
                        name = s.Name,
                        type = TypeOf(s.SensorType),
                        unit = UnitOf(s.SensorType)
                    }).ToArray()
                }).ToArray()
            };
        }
    }

    /// <summary>Aktuelle Werte: wird jede Sekunde geschickt. Kompakt: Sensor-ID -> Wert.</summary>
    public object Values()
    {
        lock (_lock)
        {
            var v = new Dictionary<string, float?>();
            foreach (var (hw, _) in All(_pc.Hardware))
                foreach (var s in hw.Sensors)
                    v[s.Identifier.ToString()] = s.Value is float f && !float.IsNaN(f) && !float.IsInfinity(f)
                        ? MathF.Round(f, 2) : null;
            return new { type = "values", t = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), v };
        }
    }

    private static string Kind(IHardware h) => h.HardwareType switch
    {
        HardwareType.Memory => h.Identifier.ToString() switch
        {
            "/ram" => "ram",      // Arbeitsspeicher gesamt
            "/vram" => "vmem",    // virtueller Speicher (Auslagerung)
            _ => "dimm"           // einzelner RAM-Riegel
        },
        HardwareType.Cpu => "cpu",
        HardwareType.GpuNvidia or HardwareType.GpuAmd or HardwareType.GpuIntel => "gpu",
        HardwareType.Storage => "drive",
        HardwareType.Motherboard => "board",
        HardwareType.SuperIO => "chip",
        HardwareType.Network => "nic",
        HardwareType.Cooler => "cooler",
        HardwareType.Psu => "psu",
        _ => "other"
    };

    private static string TypeOf(SensorType t) => t switch
    {
        SensorType.Temperature => "temp",
        SensorType.Load => "load",
        SensorType.Clock => "clock",
        SensorType.Power => "power",
        SensorType.Voltage => "volt",
        SensorType.Current => "current",
        SensorType.Fan => "fan",
        SensorType.Control => "control",
        SensorType.Level => "level",
        SensorType.Data or SensorType.SmallData => "data",
        SensorType.Throughput => "rate",
        SensorType.Frequency => "freq",
        _ => "other"
    };

    private static string UnitOf(SensorType t) => t switch
    {
        SensorType.Temperature => "°C",
        SensorType.Load or SensorType.Control or SensorType.Level => "%",
        SensorType.Clock => "MHz",
        SensorType.Power => "W",
        SensorType.Voltage => "V",
        SensorType.Current => "A",
        SensorType.Fan => "RPM",
        SensorType.Data => "GB",
        SensorType.SmallData => "MB",
        SensorType.Throughput => "B/s",
        SensorType.Frequency => "Hz",
        _ => ""
    };

    public void Dispose()
    {
        lock (_lock) _pc.Close();
    }
}
