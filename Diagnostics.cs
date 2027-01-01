#if TEST
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
sealed partial class PromptBar {
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern IntPtr SendMessage(IntPtr h,int message,IntPtr wParam,IntPtr lParam);
    void EnterInBox() {
        // RichEdit handles Return on key-down. Target only this control.
        SendMessage(box.Handle,0x100,(IntPtr)Keys.Return,(IntPtr)1);
        SendMessage(box.Handle,0x102,(IntPtr)13,(IntPtr)1);
        SendMessage(box.Handle,0x101,(IntPtr)Keys.Return,(IntPtr)0xc0000001L);
    }
    [STAThread] static void Main(string[] args) {
        SetProcessDpiAwarenessContext(new IntPtr(-4));
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using(var bar=new PromptBar()) {
            Checks.Unit();
            if(args.Length==1 && args[0]=="--render") {bar.RenderTest();return;}
            if(args.Length!=0) { Environment.ExitCode=2;return; }
            foreach(var p in System.Diagnostics.Process.GetProcessesByName("ChatGPT")) using(p) {
                if(p.MainWindowHandle==IntPtr.Zero || !Editor.IsHost(p.MainWindowHandle)) continue;
                var root=System.Windows.Automation.AutomationElement.FromHandle(p.MainWindowHandle);
                var fields=root.FindAll(System.Windows.Automation.TreeScope.Descendants,
                    new System.Windows.Automation.PropertyCondition(System.Windows.Automation.AutomationElement.ControlTypeProperty,System.Windows.Automation.ControlType.Edit));
                if(fields.Count==1 && fields[0].Current.ClassName.StartsWith("ProseMirror") && !fields[0].Current.IsOffscreen) {
                    if(p.MainWindowHandle==Editor.GetForegroundWindow()) fields[0].SetFocus();
                }
            }
            var timer=new Timer{Interval=1200};
            timer.Tick+=async delegate {timer.Stop();await bar.TestUI();Application.ExitThread();};
            timer.Start();Application.Run();
        }
    }
    void Save(string name) {
        Fit(docked?35f/36:1.25f,1400,950);
        using(var b=new Bitmap(Width,Height)) {
            DrawToBitmap(b,new Rectangle(0,0,Width,Height));
            // WinForms DrawToBitmap omits the native RichEdit child.
            if(Reviewing) using(var g=Graphics.FromImage(b)) {
                TextRenderer.DrawText(g,box.Text,box.Font,box.Bounds,box.ForeColor,box.BackColor,
                    TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.TextBoxControl);
            }
            b.Save(name+".png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    void RenderTest() {
        empty=false;SetDocked(true);
        Save("button");
        Expect("Single docked button",Width==35 && Height==35 && Region==null);
        history.Remember("1","a","b"); Save("undo");
        Expect("Undo hit bounds",Width==70 && Hit(new Point(34,17))==0 && Hit(new Point(35,17))==1);
        SetTheme(Color.FromArgb(38,38,38));Save("undo-dark");
        Expect("Dark editor contrast",dark && box.ForeColor.GetBrightness()>box.BackColor.GetBrightness()+.5f);
        using(busy=new System.Threading.CancellationTokenSource()) {
            Fit(35f/36,1400,950);
            Expect("Single cancel target",Width==35 && Hit(new Point(18,17))==0);
        }
        busy=null;SetDocked(false);Fit(35f/36,1400,950);
        Expect("Floating fallback",Width==70 && Region!=null);
        SetTheme(Color.White);
        review=new Editor.Draft();original="帮我美化登录页，别改登录逻辑。";
        candidate="请在现有视觉风格的基础上美化登录页，优化表单布局、间距和对齐，用字号和配色突出登录按钮。确保输入提示和错误信息清晰易读，控件各状态易于区分。仅调整界面样式，不要改动登录逻辑或现有交互流程。";
        warning="";LoadEditor();Save("preview");
        Expect("Light editor contrast",!dark && box.BackColor.GetBrightness()>box.ForeColor.GetBrightness()+.5f);
        Expect("Native control created",box.Handle!=IntPtr.Zero);
        Expect("Editor text loaded",box.Text==candidate && !Changed && CanUse);
        box.SelectAll();box.SelectedText="  ";
        Expect("Whitespace rejected",!CanUse);
        box.SelectAll();box.SelectedText="第一行";
        box.Select(box.TextLength,0);
        EnterInBox();
        box.SelectedText="第二行";
        Console.WriteLine("Newline test length {0}, line count {1}",edited.Length,box.Lines.Length);
        Expect("Enter inserts newline",edited=="第一行\n第二行" && Changed && CanUse);
        ClickAt(56,h-36);
        Expect("Revert to suggestion",!Changed && box.Text==candidate);
        box.Text=new string('测',24001);
        Expect("Overlength blocked",!CanUse);
        original=new string('长',5000);candidate=new string('长',10000)+"\nEND";
        warning="请核对数字、路径或原文中的标识";Fit(1.25f,1400,950);
        LoadEditor();Save("overflow");
    }
    static void Expect(string label,bool actual) {
        Console.WriteLine(label+" = "+actual);
        if(!actual) Environment.ExitCode=1;
    }
    void ClickAt(float x,float y) {OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,(int)(x*scale),(int)(y*scale),0));}
    async Task TestUI() {
        Console.WriteLine("Foreground: bar={0}, desktop={1}",Editor.GetForegroundWindow()==Handle,Editor.IsHost(Editor.GetForegroundWindow()));
        var d=Editor.Locate();
        Console.WriteLine("Bar visible={0} bounds={1} focused={2}",Visible,Bounds,d!=null);
        if(!Visible || d==null || !String.IsNullOrWhiteSpace(d.Read())) {Console.WriteLine("Skip: need focused blank editor");Environment.ExitCode=2;return;}
        string blank=d.Read(), test="修复页面报错\n保留现有 API。", expanded=Enhance.Local(test);
        string modified=expanded+"\n请列出验证步骤。";
        try {
            d.Write(blank,test);await Task.Delay(550);
            Expect("Docked single button",docked && Width==Height);
            Console.WriteLine("Docked bounds={0} background={1}",Bounds,surface);
            local=true;ClickAt(18,18);await Task.Delay(500);
            Expect("Preview leaves draft intact",Reviewing && d.Read()==test);
            if(!Reviewing) return;
            Activate();box.Focus();await Task.Delay(650);
            Expect("Editor focused through polling",box.Focused && Reviewing);
            box.SelectAll();box.SelectedText="   ";
            ClickAt(w-60,h-36);
            Expect("Whitespace blocked",Reviewing && !CanUse && d.Read()==test);
            ClickAt(46,h-36);
            Expect("Revert edits",edited==expanded && !Changed);
            box.SelectAll();box.SelectedText="不采用这段文字";
            ClickAt(w-160,h-34);await Task.Delay(550);
            Expect("Discard",!Reviewing && d.Read()==test && history.Initial==null);
            ClickAt(18,18);await Task.Delay(350);
            if(!Reviewing) {Expect("Second preview",false);return;}
            Activate();box.Focus();box.Select(box.TextLength,0);
            // Only the test control receives the newline. No global keystrokes.
            EnterInBox();
            box.SelectedText="请列出验证步骤。";
            await Task.Delay(650);
            Expect("Multiline editing",Reviewing && edited==modified && d.Read()==test);
            if(edited!=modified) return;
            ClickAt(w-60,h-36);await Task.Delay(900);
            Expect("Use edited version",d.Read()==modified && history.CanUndo(d.Key,d.Read()));
            Expect("Docked undo pair",docked && Width==2*Height);
            ClickAt(54,18);await Task.Delay(550);
            Expect("Restore initial text",d.Read()==test && history.Initial==null);
        } finally {
            if(Reviewing) {Dismiss();SetForegroundWindow(d.Window);System.Threading.Thread.Sleep(100);}
            var s=d.Read();
            if((s==test || s==expanded || s==modified) && d.Match(s)) d.Write(s,blank);
        }
        await Task.Delay(300);Expect("Original blank restored",d.Read()==blank);
    }
}
#endif
