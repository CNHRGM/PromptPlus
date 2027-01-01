using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

internal sealed class DesktopLifetime {
    // A package activation can precede the first Electron window. Once a
    // window exists, allow only a short gap for restarts and window swaps.
    const long StartupMs=30000, CloseMs=1600;
    readonly Stopwatch clock=Stopwatch.StartNew();
    long lastSeen=-1;
    IntPtr window;
    int pid;
    readonly int session=Process.GetCurrentProcess().SessionId;

    internal bool KeepRunning(bool open,long elapsed) {
        if(open) lastSeen=elapsed;
        return lastSeen<0 ? elapsed<StartupMs : elapsed-lastSeen<CloseMs;
    }
    internal bool Tick() {
        return KeepRunning(HasWindow(),clock.ElapsedMilliseconds);
    }

    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr handle);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr handle,out int id);
    internal bool HasWindow() {
        int current;
        if(window!=IntPtr.Zero && IsWindowVisible(window) &&
           GetWindowThreadProcessId(window,out current)!=0 && current==pid) return true;
        window=IntPtr.Zero;
        foreach(string name in new[]{"ChatGPT","Codex"}) {
            foreach(var p in Process.GetProcessesByName(name)) using(p) {
                if(window!=IntPtr.Zero) continue;
                try {
                    if(p.SessionId!=session) continue;
                    IntPtr h=p.MainWindowHandle;
                    if(h==IntPtr.Zero || !IsDesktopImage(p.ProcessName,p.MainModule.FileName)) continue;
                    window=h;
                    pid=p.Id;
                } catch(InvalidOperationException) {
                    // The process can vanish while its window is being queried.
                } catch(System.ComponentModel.Win32Exception) {}
            }
            if(window!=IntPtr.Zero) return true;
        }
        return false;
    }

    internal static bool IsDesktopImage(string name,string path) {
        if(name.Equals("ChatGPT",StringComparison.OrdinalIgnoreCase))
            return path.IndexOf(@"\OpenAI.Codex_",StringComparison.OrdinalIgnoreCase)>=0;
        return name.Equals("Codex",StringComparison.OrdinalIgnoreCase)
            && !path.EndsWith(@"\resources\codex.exe",StringComparison.OrdinalIgnoreCase);
    }
}
