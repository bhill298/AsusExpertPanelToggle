using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

internal static class ToggleExpertPanel
{
    private const string PanelPath = @"C:\Program Files\ASUS ExpertPanel\panel.exe";
    private delegate bool EnumProc(IntPtr window, IntPtr parameter);
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumProc callback, IntPtr parameter);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr window);
    [DllImport("user32.dll")] private static extern bool ShowWindowAsync(IntPtr window, int command);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr window, out Rect rectangle);
    [DllImport("user32.dll")] private static extern IntPtr SendMessageTimeout(IntPtr window, uint message, IntPtr wparam, IntPtr lparam, uint flags, uint timeout, out IntPtr result);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr window, System.Text.StringBuilder text, int count);
    [DllImport("shell32.dll")] private static extern int Shell_NotifyIconGetRect(ref NotifyIconIdentifier identifier, out Rect rectangle);
    [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr window, uint message, IntPtr wparam, IntPtr lparam);
    [DllImport("user32.dll")] private static extern bool AllowSetForegroundWindow(uint processId);
    [StructLayout(LayoutKind.Sequential)] private struct NotifyIconIdentifier { public uint Size; public IntPtr Window; public uint Id; public Guid Guid; }
    private static bool OpenFromTray(List<IntPtr> windows, bool inspect, System.Text.StringBuilder report)
    {
        foreach (var window in windows)
        for (uint id = 1; id <= 16; id++)
        {
            var identifier = new NotifyIconIdentifier { Size = (uint)Marshal.SizeOf(typeof(NotifyIconIdentifier)), Window = window, Id = id };
            Rect rect;
            if (Shell_NotifyIconGetRect(ref identifier, out rect) != 0) continue;
            report.AppendLine("Tray callback window=" + window + " icon=" + id);
            if (inspect) return true;
            uint processId; GetWindowThreadProcessId(window, out processId);
            AllowSetForegroundWindow(processId);
            // ExpertPanel's bundled WinForms NotifyIcon uses callback 0x800.
            // WM_LBUTTONUP raises its Click handler without injecting mouse input.
            return PostMessage(window, 0x800, new IntPtr(id), new IntPtr(0x202));
        }
        return false;
    }
    [StructLayout(LayoutKind.Sequential)] private struct Rect { public int Left, Top, Right, Bottom; }

    [STAThread]
    private static void Main(string[] args)
    {
        bool created;
        using (var mutex = new Mutex(true, "Local\\ExpertPanelToggleLauncher", out created))
        {
            if (!created) return;
            try
            {
                var ids = new HashSet<uint>();
                foreach (var process in Process.GetProcessesByName("panel"))
                using (process)
                {
                    try
                    {
                        if (string.Equals(process.MainModule.FileName, PanelPath, StringComparison.OrdinalIgnoreCase))
                            ids.Add((uint)process.Id);
                    }
                    catch (System.ComponentModel.Win32Exception) { }
                    catch (InvalidOperationException) { }
                }
                var visible = new List<IntPtr>();
                var all = new List<IntPtr>();
                var report = new System.Text.StringBuilder();
                EnumWindows(delegate(IntPtr window, IntPtr unused)
                {
                    uint id;
                    GetWindowThreadProcessId(window, out id);
                    Rect rect;
                    if (ids.Contains(id)) { all.Add(window); var title = new System.Text.StringBuilder(512); GetWindowText(window, title, 512); GetWindowRect(window, out rect); report.AppendLine(window + " visible=" + IsWindowVisible(window) + " title=" + title + " size=" + (rect.Right-rect.Left) + "x" + (rect.Bottom-rect.Top)); }
                    if (ids.Contains(id) && IsWindowVisible(window) && !IsIconic(window)
                        && GetWindowRect(window, out rect) && rect.Right - rect.Left > 100 && rect.Bottom - rect.Top > 100)
                        visible.Add(window);
                    return true;
                }, IntPtr.Zero);
                if (args.Length > 0 && args[0] == "--inspect") { OpenFromTray(all, true, report); File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "windows.txt"), report.ToString()); return; }
                if (visible.Count > 0)
                {
                    foreach (var window in all) { IntPtr result; SendMessageTimeout(window, 0x0006, IntPtr.Zero, IntPtr.Zero, 2, 300, out result); }
                }
                else if (!OpenFromTray(all, false, report))
                {
                    Process.Start(new ProcessStartInfo(PanelPath, "--openPanel=true")
                    {
                        WorkingDirectory = Path.GetDirectoryName(PanelPath),
                        UseShellExecute = true
                    });
                }
                Thread.Sleep(350);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not " + (args.Length > 0 && args[0] == "--inspect" ? "write the ExpertPanel window report." : "toggle ExpertPanel at " + PanelPath + ".") + Environment.NewLine + ex.Message, "ExpertPanel toggle", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { mutex.ReleaseMutex(); }
        }
    }
}
