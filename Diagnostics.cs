#if TEST
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
sealed partial class PromptBar {
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    [STAThread] static void Main() {
        SetProcessDpiAwarenessContext(new IntPtr(-4));
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using(var bar=new PromptBar()) {
            Checks.Unit();
            if(System.IO.Path.GetFileName(Application.ExecutablePath)=="Render.exe") {bar.RenderTest();return;}
            bar.RenderTest();bar.Dismiss();bar.history.Clear();
            foreach(var p in System.Diagnostics.Process.GetProcessesByName("ChatGPT")) using(p) {
                if(p.MainWindowHandle==IntPtr.Zero || !Editor.IsHost(p.MainWindowHandle)) continue;
                var root=System.Windows.Automation.AutomationElement.FromHandle(p.MainWindowHandle);
                var fields=root.FindAll(System.Windows.Automation.TreeScope.Descendants,
                    new System.Windows.Automation.PropertyCondition(System.Windows.Automation.AutomationElement.ControlTypeProperty,System.Windows.Automation.ControlType.Edit));
                if(fields.Count==1 && fields[0].Current.ClassName.StartsWith("ProseMirror") && !fields[0].Current.IsOffscreen) {
                    if(p.MainWindowHandle==Editor.GetForegroundWindow()) fields[0].SetFocus();
                }
            }
            var timer=new Timer{Interval=800};
            timer.Tick+=async delegate {timer.Stop();await bar.TestUI();Application.ExitThread();};
            timer.Start();Application.Run();
        }
    }
    void Save(string name) {
        Fit(1.25f,1400,950);
        using(var b=new Bitmap(Width,Height)) {
            DrawToBitmap(b,new Rectangle(0,0,Width,Height));
            b.Save(name+".png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    void RenderTest() {
        empty=false;
        Save("button");
        history.Remember("1","a","b"); Save("undo");
        review=new Editor.Draft();original="帮我美化登录页，别改登录逻辑。";
        candidate="请在现有视觉风格的基础上美化登录页，优化表单布局、间距和对齐，用字号和配色突出登录按钮。确保输入提示和错误信息清晰易读，控件各状态易于区分。仅调整界面样式，不要改动登录逻辑或现有交互流程。";
        warning="";Save("preview");
        original=new string('长',5000);candidate=new string('长',10000)+"\nEND";
        warning="请核对数字、路径或原文中的标识";Fit(1.25f,1400,950);
        ScrollPart(false,999);Save("overflow");
    }
    void ClickAt(float x,float y) {OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,(int)(x*scale),(int)(y*scale),0));}
    async Task TestUI() {
        var d=Editor.Locate();
        Console.WriteLine("Bar visible={0} bounds={1} focused={2}",Visible,Bounds,d!=null);
        if(!Visible || d==null || !String.IsNullOrWhiteSpace(d.Read())) {Console.WriteLine("Skip: need focused blank editor");return;}
        string blank=d.Read(), test="修复页面报错\n保留现有 API。", expanded=Enhance.Local(test);
        try {
            d.Write(blank,test);await Task.Delay(550);
            local=true;ClickAt(18,18);await Task.Delay(500);
            Console.WriteLine("Preview={0}, unmodified={1}",Reviewing,d.Read()==test);
            ClickAt(w-160,h-34);await Task.Delay(300);
            Console.WriteLine("Declined={0}",!Reviewing && d.Read()==test);
            ClickAt(18,18);await Task.Delay(250);
            ClickAt(w-60,h-36);await Task.Delay(600);
            Console.WriteLine("Applied={0}, undo active={1}",d.Read()==expanded,history.CanUndo(d.Key,d.Read()));
            ClickAt(54,18);await Task.Delay(500);
            Console.WriteLine("Restored={0}, history cleared={1}",d.Read()==test,history.Initial==null);
        } finally {
            var s=d.Read();
            if(s==test || s==expanded) d.Write(s,blank);
        }
        await Task.Delay(300);Console.WriteLine("Original blank restored={0}",d.Read()==blank);
    }
}
#endif
