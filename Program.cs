using System;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;

[assembly:System.Reflection.AssemblyProduct(SetupLifetime.Product)]
[assembly:System.Reflection.AssemblyTitle(SetupLifetime.Title)]
[assembly:System.Reflection.AssemblyDescription("Windows 版 Codex 提示词增强工具")]
[assembly:System.Reflection.AssemblyFileVersion("2.4.0.0")]
[assembly:System.Reflection.AssemblyInformationalVersion("2.4")]

static class Program {
    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    [STAThread] static int Main(string[] args) {
        SetProcessDpiAwarenessContext(new IntPtr(-4));
        string mode=args.Length==0 ? "" : args[0];
        if(args.Length>1 || (mode!="" && mode!="--install" && mode!="--uninstall" && mode!="--follow" && mode!="--prepare-update" && mode!="--setup")) return 2;
        if(mode!="--follow") {
            try { AutoStart.Configure(mode); }
            catch(Exception ex) {
                Console.Error.WriteLine(ex.Message);
                if(mode!="") return 1;
                MessageBox.Show("无法设置随 Codex 启动。"+ex.Message,SetupLifetime.Title);
            }
            if(mode!="") return 0;
        }
        // Share the lock with the portable builds released under the original name.
        bool first;
        using(var mutex=new Mutex(true,@"Local\CodexPromptBar.UI.1",out first)) {
            if(!first) return 0;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using(var self=System.Diagnostics.Process.GetCurrentProcess())
            using(var stop=new EventWaitHandle(false,EventResetMode.AutoReset,SetupLifetime.ExitSignal(self.Id)))
            using(var bar=new PromptBar(new DesktopLifetime(),stop)) Application.Run();
        }
        return 0;
    }
}
