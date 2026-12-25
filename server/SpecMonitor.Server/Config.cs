using System.Text.Json;

namespace SpecMonitor.Server;

/// <summary>Einstellungen, gespeichert unter %AppData%\SpecMonitor Official\config.json (getrennt von den Demo-Versionen)</summary>
public sealed class Config
{
    public List<PairedDevice> Devices { get; set; } = new();
    public int IntervalMs { get; set; } = 1000;
    public string? Language { get; set; }   // "de" oder "en"; leer = vom Installer / von Windows

    private static string Dir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpecMonitor Official");
    private static string FilePath => Path.Combine(Dir, "config.json");
    private readonly object _lock = new();

    public static Config Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<Config>(File.ReadAllText(FilePath)) ?? new Config();
        }
        catch { /* kaputte Datei -> neu anfangen */ }
        return new Config();
    }

    public void Save()
    {
        lock (_lock)
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
    }

    public PairedDevice? FindByToken(string? token)
    {
        if (string.IsNullOrEmpty(token)) return null;
        lock (_lock) return Devices.FirstOrDefault(d => d.Token == token);
    }

    public void AddDevice(PairedDevice d)
    {
        lock (_lock) Devices.Add(d);
        Save();
    }

    public void ClearDevices()
    {
        lock (_lock) Devices.Clear();
        Save();
    }
}

public sealed class PairedDevice
{
    public string Name { get; set; } = "";
    public string Token { get; set; } = "";
    public DateTime PairedAt { get; set; }
}
