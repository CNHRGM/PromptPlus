#if TEST
using System;
using System.Threading;
using System.Threading.Tasks;

class Checks {
    static void Check(bool test) {if(!test) throw new Exception("Failed check");}
    internal static void Unit() {
        var app=new DesktopLifetime();
        Check(app.KeepRunning(false,0) && app.KeepRunning(false,29000));
        Check(!app.KeepRunning(false,30000));
        app=new DesktopLifetime();
        Check(app.KeepRunning(true,0) && app.KeepRunning(false,1200));
        Check(app.KeepRunning(true,1500) && app.KeepRunning(false,2800));
        Check(!app.KeepRunning(false,3100));
        Check(new DesktopLifetime().KeepRunning(true,0));
        Check(DesktopLifetime.IsDesktopImage("ChatGPT",@"C:\Apps\OpenAI.Codex_1\app\ChatGPT.exe"));
        Check(!DesktopLifetime.IsDesktopImage("ChatGPT",@"C:\Apps\ChatGPT\ChatGPT.exe"));
        Check(DesktopLifetime.IsDesktopImage("Codex",@"C:\Apps\Codex\Codex.exe"));
        Check(!DesktopLifetime.IsDesktopImage("codex",@"C:\Apps\Codex\resources\codex.exe"));
        Check(AutoStart.Query.Contains(AutoStart.AppId));
        Console.WriteLine("Desktop startup / restart / last window / CLI isolation: OK");
        var h=new History();
        h.Remember("1","原稿","A");
        Check(h.CanUndo("1","A") && !h.CanUndo("2","A") && !h.CanUndo("1","new"));
        h.Remember("1","A","B"); Check(h.Initial=="原稿" && h.CanUndo("1","B"));
        h.Remember("1","C","D"); Check(h.Initial=="C");
        h.Remember("2","D","E"); Check(h.Initial=="D");
        h.Clear(); Check(!h.CanUndo("2","E"));
        foreach(string s in new string[]{"  ","@abc test","\ufffc","/init",new string('a',12001)}){
            bool rejected=false;
            try{Enhance.Validate(s);}catch{rejected=true;}
            Check(rejected);
        }
        Check(Enhance.Parse("{\"prompt\":\"abc\\r\\n你好\"}","abc")=="abc\n你好");
        Check(Enhance.Local("修复报错").Contains("复现"));
        Check(Enhance.Local("先别改代码，查导出失败").Contains("不执行修改"));
        Check(Enhance.Intent("帮我美化登录页，别改登录逻辑。")=="界面");
        Check(Enhance.Intent("总结文章")=="总结");
        Check(Enhance.Caution("30字", "50字")!="");
        Check(Enhance.Caution("只分析", "现在就做")!="");
        Console.WriteLine("History / validation / parsing / local: OK");
    }
    [STAThread] static void Main(string[] args) {
        Unit();
        if(args.Length==1 && args[0]=="--offline") return;
        if(args.Length!=0) {
            Console.Error.WriteLine("Usage: Checks.exe [--offline]");
            Environment.ExitCode=2;
            return;
        }
        string cli=null;
        foreach(var p in System.Diagnostics.Process.GetProcessesByName("ChatGPT")) using(p) {
            if(p.MainWindowHandle!=IntPtr.Zero && Editor.IsHost(p.MainWindowHandle)) cli=Enhance.Cli(p.MainWindowHandle);
        }
        if(cli==null){ Console.Error.WriteLine("Codex unavailable");Environment.ExitCode=1;return; }
        foreach(var prompt in new[]{"帮我美化登录页，别改登录逻辑。","查一下导出 CSV 时中文乱码的原因，先别改代码。","给我写一段30字以内的春游通知，不写日期。"})
        using(var cts=new CancellationTokenSource(75000)) {
            try {
                var result=Enhance.Run(cli,prompt,cts.Token).GetAwaiter().GetResult();
                Console.WriteLine("AI OK: "+result);
                Check(result.Length>0 && Enhance.Caution(prompt,result)=="");
                var h=new History();
                h.Remember("active","测试原稿",result);
                Check(h.CanUndo("active",result) && h.Initial=="测试原稿");
            } catch(Exception e) {Console.WriteLine(e.GetType().Name+" "+e.Message); Environment.ExitCode=1;}
        }
    }
}
#endif
