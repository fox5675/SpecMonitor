using System.Management;
using System.Text.RegularExpressions;
using LibreHardwareMonitor.Hardware;

namespace SpecMonitor.Server;

/// <summary>
/// Eckdaten der Hardware (Kerne, Sockel, RAM-Takt, Laufwerksbuchstaben …) direkt aus Windows (WMI).
/// Funktioniert für jede Hardware – nichts ist fest eingetragen.
/// Was Windows nicht liefert, wird einfach weggelassen.
/// Schlüssel sind sprachneutral (cores, socket, letter …) – die App übersetzt sie.
/// </summary>
public static class Specs
{
    private static List<ManagementBaseObject> Query(string wql)
    {
        try
        {
            using var s = new ManagementObjectSearcher(wql);
            return s.Get().Cast<ManagementBaseObject>().ToList();
        }
        catch { return new(); }
    }

    private static string? Str(ManagementBaseObject o, string prop)
    {
        try { return o[prop]?.ToString()?.Trim(); } catch { return null; }
    }

    private static long Num(ManagementBaseObject o, string prop)
    {
        try { return Convert.ToInt64(o[prop] ?? 0); } catch { return 0; }
    }

    private static string Size(double gb) => gb >= 1000 ? $"{gb / 1024:0.##} TB" : $"{gb:0} GB";

    /// <summary>Entfernt Datenmüll aus Namen, z. B. "M8D3>?>?> } (#3)" -> "M8D3 (#3)".</summary>
    public static string CleanName(string name)
    {
        var n = Regex.Replace(name, @"[^\x20-\x7E\u00A0-\u024F]", "");
        n = Regex.Replace(n, @"[<>{}?|]+[^()]*?(?=\s*\(#\d+\)\s*$|$)", "");
        return Regex.Replace(n, @"\s{2,}", " ").Trim();
    }

    public static Dictionary<string, string> For(IHardware h)
    {
        var d = new Dictionary<string, string>();
        try
        {
            switch (h.HardwareType)
            {
                case HardwareType.Cpu: Cpu(d); break;
                case HardwareType.GpuAmd or HardwareType.GpuNvidia or HardwareType.GpuIntel: Gpu(h, d); break;
                case HardwareType.Memory when h.Identifier.ToString() == "/ram": Ram(d); break;
                case HardwareType.Storage: Drive(h, d); break;
            }
        }
        catch { /* Eckdaten sind Bonus – nie abstürzen */ }
        return d;
    }

    private static void Cpu(Dictionary<string, string> d)
    {
        var p = Query("SELECT NumberOfCores, NumberOfLogicalProcessors, MaxClockSpeed, SocketDesignation, L3CacheSize FROM Win32_Processor").FirstOrDefault();
        if (p == null) return;
        if (Num(p, "NumberOfCores") > 0) d["cores"] = Num(p, "NumberOfCores").ToString();
        if (Num(p, "NumberOfLogicalProcessors") > 0) d["threads"] = Num(p, "NumberOfLogicalProcessors").ToString();
        if (Num(p, "MaxClockSpeed") > 0) d["baseClock"] = $"{Num(p, "MaxClockSpeed")} MHz";
        var socket = Str(p, "SocketDesignation");
        if (!string.IsNullOrEmpty(socket)) d["socket"] = socket;
        var l3 = Num(p, "L3CacheSize");
        if (l3 > 0) d["l3"] = l3 >= 1024 ? $"{l3 / 1024} MB" : $"{l3} KB";
    }

    private static void Gpu(IHardware h, Dictionary<string, string> d)
    {
        var total = h.Sensors.FirstOrDefault(s => s.SensorType == SensorType.SmallData && s.Name == "GPU Memory Total")?.Value;
        if (total is > 0) d["vram"] = total.Value >= 1024 ? $"{Math.Round(total.Value / 1024f)} GB" : $"{total.Value:0} MB";

        var vc = Query("SELECT Name, DriverVersion FROM Win32_VideoController")
            .FirstOrDefault(o => string.Equals(Str(o, "Name"), h.Name, StringComparison.OrdinalIgnoreCase));
        var drv = vc == null ? null : Str(vc, "DriverVersion");
        if (!string.IsNullOrEmpty(drv)) d["driver"] = drv;
    }

    private static void Ram(Dictionary<string, string> d)
    {
        var mods = Query("SELECT Capacity, ConfiguredClockSpeed, Speed FROM Win32_PhysicalMemory");
        if (mods.Count == 0) return;
        var caps = mods.Select(m => Num(m, "Capacity") / 1024.0 / 1024 / 1024).ToList();
        d["size"] = $"{caps.Sum():0} GB";
        d["modules"] = caps.Distinct().Count() == 1 ? $"{mods.Count} × {caps[0]:0} GB" : mods.Count.ToString();
        var speed = mods.Select(m => Num(m, "ConfiguredClockSpeed")).Where(v => v > 0).DefaultIfEmpty(0).Max();
        if (speed == 0) speed = mods.Select(m => Num(m, "Speed")).DefaultIfEmpty(0).Max();
        if (speed > 0) d["speed"] = $"{speed} MT/s";
    }

    private static void Drive(IHardware h, Dictionary<string, string> d)
    {
        var id = h.Identifier.ToString();
        d["type"] = id.StartsWith("/nvme") ? "nvme" : id.StartsWith("/ssd") ? "ssd" : id.StartsWith("/hdd") ? "hdd" : "drive";

        var total = h.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Data && s.Name == "Total Space")?.Value;
        if (total is > 0) d["capacity"] = Size(total.Value);

        // Laufwerksbuchstaben: passendes Windows-Laufwerk über den Modellnamen finden
        var disk = FindDisk(h.Name);
        if (disk != null && LettersByDisk().TryGetValue(disk.Value, out var letters) && letters.Count > 0)
            d["letter"] = string.Join(" ", letters.Distinct().OrderBy(x => x));
    }

    private static string Norm(string s) => Regex.Replace(s, @"[^A-Za-z0-9]", "").ToUpperInvariant();

    /// <summary>Windows-Laufwerksnummer (PhysicalDrive-Index) zum Modellnamen, sonst null.</summary>
    private static int? FindDisk(string lhmName)
    {
        var want = Norm(lhmName);
        if (want.Length == 0) return null;
        var hits = Query("SELECT Index, Model FROM Win32_DiskDrive")
            .Where(o => { var m = Norm(Str(o, "Model") ?? ""); return m.Length > 0 && (m == want || m.Contains(want) || want.Contains(m)); })
            .ToList();
        return hits.Count == 1 ? (int)Num(hits[0], "Index") : null; // nur eindeutige Treffer, sonst lieber nichts
    }

    /// <summary>Laufwerksnummer -> Buchstaben (C:, D: …), über die Partitions-Zuordnung von Windows.</summary>
    private static Dictionary<int, List<string>> LettersByDisk()
    {
        var map = new Dictionary<int, List<string>>();
        foreach (var r in Query("SELECT Antecedent, Dependent FROM Win32_LogicalDiskToPartition"))
        {
            var disk = Regex.Match(Str(r, "Antecedent") ?? "", @"Disk #(\d+)");
            var letter = Regex.Match(Str(r, "Dependent") ?? "", @"DeviceID=""([A-Z]:)""");
            if (!disk.Success || !letter.Success) continue;
            var i = int.Parse(disk.Groups[1].Value);
            if (!map.TryGetValue(i, out var list)) map[i] = list = new List<string>();
            list.Add(letter.Groups[1].Value);
        }
        return map;
    }

    /// <summary>Diagnose für /api/debug: was Windows über die Laufwerke weiß.</summary>
    public static object DiskDebug() => new
    {
        disks = Query("SELECT Index, Model, DeviceID FROM Win32_DiskDrive")
            .Select(o => new { index = Num(o, "Index"), model = Str(o, "Model"), deviceId = Str(o, "DeviceID") }).ToArray(),
        letters = LettersByDisk()
    };
}
