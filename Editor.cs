using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Windows.Forms;
using AE = System.Windows.Automation.AutomationElement;

internal static class Editor {
    internal sealed class Draft {
        internal IntPtr Window;
        internal AE Field;
        internal string Key;
        internal ValuePattern Value;
        internal string Read() { return Normalize(Value.Current.Value); }
        internal static string Normalize(string s) { return (s??"").Replace("\r\n","\n").Replace('\r','\n'); }
        internal bool Same(Draft other) { return other!=null && Window==other.Window && Key==other.Key; }
        internal bool Match(string before) { return Same(Locate()) && Read()==before && GetForegroundWindow()==Window; }
        internal void Write(string before,string text) {
            if (!Match(before)) throw new InvalidOperationException("草稿或窗口已变，未写入");
            Value.SetValue(text);
        }
    }
    internal static Draft Locate() {
        IntPtr h=GetForegroundWindow();
        if(!IsHost(h)) return null;
        var el=AE.FocusedElement;
        if (el==null || el.Current.ControlType!=ControlType.Edit || !el.Current.ClassName.Split(' ').Contains("ProseMirror")) return null;
        int pid;
        GetWindowThreadProcessId(h,out pid);
        if(el.Current.ProcessId!=pid || el.Current.IsOffscreen || !el.Current.IsEnabled || el.Current.IsPassword) return null;
        object obj;
        if(!el.TryGetCurrentPattern(ValuePattern.Pattern,out obj) || ((ValuePattern)obj).Current.IsReadOnly) return null;
        return new Draft { Window=h,Field=el,Key=String.Join(".",el.GetRuntimeId()),Value=(ValuePattern)obj };
    }
    [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd, out int process);


    internal static bool IsHost(IntPtr h) {
        int pid;
        GetWindowThreadProcessId(h, out pid);
        if (pid <= 0) return false;
        using (var p = Process.GetProcessById(pid)) {
            return p.ProcessName.Equals("Codex", StringComparison.OrdinalIgnoreCase)
                || (p.ProcessName.Equals("ChatGPT", StringComparison.OrdinalIgnoreCase)
                    && p.MainModule.FileName.IndexOf(@"\OpenAI.Codex_", StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
