using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

// The installer must only close our own UI in the interactive session.
// Older portable builds have no setup message and use the WinForms quit message.
internal static class SetupLifetime {
    // The UI window may never have been shown, e.g. when Codex is minimized.
    internal static string ExitSignal(int pid) { return @"Local\CodexPromptBar.Stop."+pid; }
    internal const string Product="Prompt+";
    internal const string Title=Product+" · 提示词增强";
    const int Quit=0x12;
    delegate bool WindowCallback(IntPtr window,IntPtr state);
    [DllImport("user32.dll")] static extern bool EnumThreadWindows(uint thread,WindowCallback callback,IntPtr state);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr window,StringBuilder text,int max);
    [DllImport("user32.dll")] static extern bool PostThreadMessage(uint thread,int message,IntPtr w,IntPtr l);

    internal static bool SameFile(string a,string b) {
        return !String.IsNullOrWhiteSpace(a) && !String.IsNullOrWhiteSpace(b) &&
            String.Equals(Path.GetFullPath(a),Path.GetFullPath(b),StringComparison.OrdinalIgnoreCase);
    }

    internal static bool IsAssistant(string path) {
        string file=Path.GetFileName(path);
        return String.Equals(file,"PromptPlus.exe",StringComparison.OrdinalIgnoreCase) ||
            String.Equals(file,"PromptBoost.exe",StringComparison.OrdinalIgnoreCase) ||
            String.Equals(file,"CodexPromptBar.exe",StringComparison.OrdinalIgnoreCase);
    }

    internal static void Stop(string path) {
        if(!IsAssistant(path)) return;
        using(var self=Process.GetCurrentProcess()) {
            foreach(var app in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(path))) using(app) {
                try {
                    if(app.Id==self.Id || app.SessionId!=self.SessionId || !SameFile(path,app.MainModule.FileName)) continue;
                    EventWaitHandle signal;
                    if(EventWaitHandle.TryOpenExisting(ExitSignal(app.Id),out signal)) {
                        using(signal) signal.Set();
                    } else {
                        // 2.3 has only the tray window until the composer is focused.
                        uint thread=0;
                        foreach(ProcessThread item in app.Threads) {
                            EnumThreadWindows((uint)item.Id,delegate(IntPtr h,IntPtr unused) {
                                var cls=new StringBuilder(128);
                                GetClassName(h,cls,cls.Capacity);
                                if(!cls.ToString().StartsWith("WindowsForms10.Window.",StringComparison.Ordinal)) return true;
                                thread=(uint)item.Id;
                                return false;
                            },IntPtr.Zero);
                            if(thread!=0) break;
                        }
                        if(thread!=0 && !app.HasExited) PostThreadMessage(thread,Quit,IntPtr.Zero,IntPtr.Zero);
                    }
                    if(!app.WaitForExit(5000)) throw new IOException("请完成优化并保存当前预览后再试。");
                } catch(InvalidOperationException) {
                    if(!app.HasExited) throw;
                }
            }
        }
    }
}
