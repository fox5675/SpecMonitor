using System.Diagnostics;
using System.Security;
using System.Security.Principal;
using System.Text;

namespace SpecMonitor.Server;

/// <summary>Firewall-Freigabe und Autostart (läuft beides mit Adminrechten).</summary>
public static class SystemSetup
{
    private const string RuleTcp = "Spec Monitor (TCP)";
    private const string RuleUdp = "Spec Monitor (UDP)";

    private static int Run(string file, string args)
    {
        var psi = new ProcessStartInfo(file, args)
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        using var p = Process.Start(psi)!;
        p.StandardOutput.ReadToEnd();
        p.WaitForExit(15000);
        return p.ExitCode;
    }

    /// <summary>
    /// Gibt die Ports frei – nur fürs eigene Heimnetz (localsubnet).
    /// Alte und doppelte Regeln mit unserem Namen werden vorher entfernt, damit es immer genau eine gibt.
    /// </summary>
    public static bool EnsureFirewall()
    {
        var ok = true;
        try
        {
            foreach (var (name, proto, port) in new[] { (RuleTcp, "TCP", AppInfo.WsPort), (RuleUdp, "UDP", AppInfo.DiscoveryPort) })
            {
                Run("netsh", $"advfirewall firewall delete rule name=\"{name}\"");
                ok &= Run("netsh", $"advfirewall firewall add rule name=\"{name}\" dir=in action=allow protocol={proto} localport={port} remoteip=localsubnet") == 0;
            }
        }
        catch { ok = false; }
        return ok;
    }

    /// <summary>Firewall-Regeln wieder entfernen (bei der Deinstallation).</summary>
    public static void RemoveFirewall()
    {
        try
        {
            Run("netsh", $"advfirewall firewall delete rule name=\"{RuleTcp}\"");
            Run("netsh", $"advfirewall firewall delete rule name=\"{RuleUdp}\"");
        }
        catch { }
    }

    public static bool IsAutostartEnabled()
    {
        try { return Run("schtasks", $"/Query /TN \"{AppInfo.TaskName}\"") == 0; }
        catch { return false; }
    }

    /// <summary>
    /// Autostart über die Aufgabenplanung (nur so startet ein Admin-Programm ohne Nachfrage).
    /// Per XML, damit Windows es nicht nach 3 Tagen beendet oder im Akkubetrieb blockiert.
    /// </summary>
    public static bool SetAutostart(bool enable)
    {
        try
        {
            if (!enable) return Run("schtasks", $"/Delete /TN \"{AppInfo.TaskName}\" /F") == 0;

            var user = SecurityElement.Escape(WindowsIdentity.GetCurrent().Name);
            var exe = SecurityElement.Escape(Environment.ProcessPath ?? Application.ExecutablePath);
            var xml = $"""
                <?xml version="1.0" encoding="UTF-16"?>
                <Task version="1.2" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
                  <RegistrationInfo><Description>{AppInfo.Name} – {AppInfo.Developer}</Description></RegistrationInfo>
                  <Triggers><LogonTrigger><Enabled>true</Enabled><UserId>{user}</UserId></LogonTrigger></Triggers>
                  <Principals><Principal id="Author"><UserId>{user}</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>
                  <Settings>
                    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>
                    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>
                    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>
                    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>
                    <Enabled>true</Enabled>
                  </Settings>
                  <Actions Context="Author"><Exec><Command>{exe}</Command></Exec></Actions>
                </Task>
                """;
            var tmp = Path.Combine(Path.GetTempPath(), "specmonitor_task.xml");
            File.WriteAllText(tmp, xml, Encoding.Unicode);
            var ok = Run("schtasks", $"/Create /TN \"{AppInfo.TaskName}\" /XML \"{tmp}\" /F") == 0;
            try { File.Delete(tmp); } catch { }
            return ok;
        }
        catch { return false; }
    }
}
