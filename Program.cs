using System;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;

static class Program {
    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    [STAThread] static int Main(string[] args) {
        SetProcessDpiAwarenessContext(new IntPtr(-4));
        bool first;
        using(var mutex=new Mutex(true,@"Local\CodexPromptBar.UI.1",out first)) {
            if(!first) return 0;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using(var bar=new PromptBar()) Application.Run();
        }
        return 0;
    }
}
