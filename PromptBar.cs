using System;
using System.Windows.Forms;

sealed partial class PromptBar : Form {
    readonly ToolTip tips=new ToolTip{InitialDelay=550,ShowAlways=true};
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    readonly History history=new History();
    readonly NotifyIcon tray=new NotifyIcon();
    System.Threading.CancellationTokenSource busy;
    Editor.Draft target,present;
    DateTime until,expires;
    string note="",pending;
    bool local,writing,quick,empty=true;
    string original,candidate,warning;
    Editor.Draft review;
    bool Reviewing {get {return review!=null;}}
    readonly Timer animate=new Timer{Interval=45};
    void Dismiss() {
        candidate=original=warning=null;review=null;hover=-1;offsetA=0;
        EnableReviewFocus(false);
        box.Visible=false;box.Clear();box.ClearUndo();edited="";
        tips.SetToolTip(this,null);Invalidate();
    }
    void Preview(Editor.Draft d,string s,string next) {
        original=s;candidate=next;review=d;warning=Enhance.Caution(s,next);
        EnableReviewFocus(true);
        hover=-1;offsetA=0;LoadEditor();tips.SetToolTip(this,null);Position();Invalidate();
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern uint GetDpiForWindow(IntPtr window);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr icon);
    void MessageFor(string s) {
        note=s;until=DateTime.UtcNow.AddSeconds(2.2);Position();Invalidate();
    }
    void SetupMenu() {
        var online=menu.Items.Add("用 Codex 优化（使用账号额度）",null,delegate {local=false;Invalidate();});
        var offline=menu.Items.Add("离线整理（不联网）",null,delegate {local=true;Invalidate();});
        menu.Items.Add(new ToolStripSeparator());
        var fast=menu.Items.Add("跳过预览，直接填入",null,delegate {quick=!quick;});
        menu.Items.Add("清除原稿记录",null,delegate{history.Clear();Invalidate();});
        menu.Items.Add("退出 "+SetupLifetime.Product,null,delegate{Application.ExitThread();});
        menu.Opening+=delegate {
            ((ToolStripMenuItem)online).Checked=!local;
            ((ToolStripMenuItem)offline).Checked=local;
            ((ToolStripMenuItem)fast).Checked=quick;
            online.Enabled=offline.Enabled=fast.Enabled=menu.Items[4].Enabled=busy==null && !writing && !Reviewing;
        };
        using(var tile=new System.Drawing.Bitmap(32,32))
        using(var g=System.Drawing.Graphics.FromImage(tile)) {
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using(var b=new System.Drawing.SolidBrush(teal)) g.FillEllipse(b,0,0,32,32);
            Star(g,System.Drawing.Brushes.White,14,18,10);
            Star(g,System.Drawing.Brushes.White,22,10,5);
            var handle=tile.GetHicon();
            using(var icon=System.Drawing.Icon.FromHandle(handle)) tray.Icon=(System.Drawing.Icon)icon.Clone();
            DestroyIcon(handle);
        }
        tray.Text=SetupLifetime.Title+" · 右键菜单";
        tray.ContextMenuStrip=menu;tray.Visible=true;
    }
    protected override void Dispose(bool disposing) {
        if(disposing) {
            if(busy!=null) busy.Cancel();
            animate.Dispose();poll.Dispose();tray.Visible=false;if(tray.Icon!=null) tray.Icon.Dispose();tray.Dispose();menu.Dispose();tips.Dispose();history.Clear();
        }
        base.Dispose(disposing);
        if(disposing && editorFont!=null) editorFont.Dispose();
    }
    readonly Timer poll=new Timer{Interval=300};
    public PromptBar(DesktopLifetime lifetime=null,System.Threading.EventWaitHandle stop=null) {
        FormBorderStyle=FormBorderStyle.None;
        StartPosition=FormStartPosition.Manual;
        ShowInTaskbar=false;
        TopMost=true;DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;
        Cursor=Cursors.Hand;
        Text=SetupLifetime.Title;InitEditor();SetupMenu();
        poll.Tick+=delegate {
            bool exit=stop!=null && stop.WaitOne(0) && !Reviewing && busy==null && !writing && !returning;
            if(exit || lifetime!=null && !lifetime.Tick()) {
                poll.Stop();
                Application.ExitThread();
                return;
            }
            Position();
        };
        animate.Tick+=delegate {Invalidate();};
        poll.Start();
    }
    protected override bool ShowWithoutActivation { get {return true;} }
    protected override CreateParams CreateParams {
        get {var p=base.CreateParams; p.ExStyle|=0x80;if(!Reviewing) p.ExStyle|=NoActivate; return p;}
    }
    protected override void WndProc(ref Message m) {
        if(m.Msg==0x21 && !Reviewing) {m.Result=(IntPtr)3;return;}
        base.WndProc(ref m);
    }
    void Position() {
        if(returning) return;
        if(history.Initial!=null && DateTime.UtcNow>expires && !writing) {history.Clear();Invalidate();}
        if(menu.Visible || IsDisposed) return;
        try {
            // The editor takes keyboard focus while typing. Do not mistake that
            // transition for a switch to another conversation.
            var foreground=Editor.GetForegroundWindow();
            bool inReview=Reviewing && foreground==Handle;
            if(Reviewing && !inReview && foreground!=review.Window && !Editor.IsHost(foreground)) {
                Hide();return;
            }
            var d=inReview?review:Editor.Locate();
            if(!writing && busy!=null && (!target.Same(d) || d.Read()!=pending)) busy.Cancel();
            if(Reviewing && !inReview && d==null) {Hide();return;}
            if(Reviewing && (!review.Same(d) || d.Read()!=original)) {
                Dismiss();
                if(inReview) {Hide();return;}
            }
            if(d==null) {present=null;Hide();return;}
            var blank=String.IsNullOrWhiteSpace(d.Read());
            if(blank!=empty) {empty=blank;Invalidate();}
            if(history.Initial!=null && !writing && (d.Key!=history.Key || !history.CanUndo(d.Key,d.Read()))) {
                history.Clear();Invalidate();
            }
            if(DateTime.UtcNow>until && note!="") {note="";Invalidate();}
            present=d;
            var r=d.Field.Current.BoundingRectangle;
            if(r.IsEmpty || r.Width<40 || r.Height<5) {Hide();return;}
            float zoom=Math.Max(1,GetDpiForWindow(d.Window)/96f);
            var screen=Screen.FromHandle(d.Window).WorkingArea;
            var host=System.Windows.Automation.AutomationElement.FromHandle(d.Window).Current.BoundingRectangle;
            var slot=System.Drawing.Rectangle.Empty;
            if(!Reviewing && note=="") {
                var area=System.Drawing.Rectangle.Intersect(screen,ComposerDock.Pixels(host));
                System.Drawing.Color background;
                slot=ComposerDock.Find(d,ComposerDock.Pixels(r),area,ShowUndo,out background);
                if(!background.IsEmpty) SetTheme(background);
                if(Editor.GetForegroundWindow()!=d.Window) {Hide();return;}
            }
            SetDocked(!slot.IsEmpty);
            if(docked) {
                Fit(slot.Height/36f,slot.Width,slot.Height);
                Location=slot.Location;
                if(!Visible) Show();
                return;
            }
            Fit(zoom,Math.Min(screen.Width,host.Width),Math.Min(screen.Height,host.Height));
            int x=(int)(r.Right+24*zoom);
            int y=(int)(r.Bottom+2*zoom);
            if(Reviewing || x+Width>Math.Min(screen.Right,host.Right)-6*zoom || x+Width>r.Right+230*zoom) {
                x=(int)Math.Max(host.Left+5,r.Right-Width);
                y=(int)(r.Top-Height-19*zoom);
            }
            Location=new System.Drawing.Point(Math.Max(screen.Left,Math.Min(screen.Right-Width,x)),
                Math.Max(screen.Top,Math.Min(screen.Bottom-Height,y)));
            if(!Visible) Show();
        } catch {if(Reviewing) Dismiss();present=null;Hide();}
    }
    protected override async void OnMouseUp(MouseEventArgs e) {
        if(writing || returning) return;
        if (!ClientRectangle.Contains(e.Location)) return;
        int n=Hit(e.Location);
        if(Reviewing) {
            if(e.Button!=MouseButtons.Left) return;
            if(n>=4) {ScrollOriginal(n==4?-1:1);return;}
            if(n<0 || (n==0 && !CanUse)) return;
            if(n==1 && Changed) {
                box.SelectAll();box.SelectedText=candidate;
                box.Select(0,0);box.ScrollToCaret();box.Focus();return;
            }
            var anchor=review;string before=original,after=edited;
            returning=true;
            try {
                bool current=await ReturnToDraft(anchor,before);
                if(n==2) {Dismiss();return;}
                if(!current) {
                    warning="请先回到原来的对话，确认草稿还在。";
                    Invalidate();return;
                }
                Dismiss();
                if(n==0) {
                    if(after!=before) await Apply(anchor,before,after,false);
                    return;
                }
            } catch {
                Dismiss();MessageFor("草稿有变动，已保留原文");return;
            } finally {returning=false;Position();}
            n=0;
        }
        if(e.Button==MouseButtons.Right) {menu.Show(this,e.Location);return;}
        if(e.Button!=MouseButtons.Left) return;
        if(note!="") {until=DateTime.MinValue;Position();return;}
        if(busy!=null) {if(n==0) busy.Cancel();return;}
        if(n<0) return;
        try {
            var d=Editor.Locate();
            if(d==null || !d.Same(present)) return;
            string s=d.Read();
            if(n==1) {
                if(!history.CanUndo(d.Key,s)) { MessageFor("还没有可以还原的草稿");return; }
                await Apply(d,s,history.Initial,true);
                return;
            }
            if(String.IsNullOrWhiteSpace(s)) return;
            Enhance.Validate(s);
            string result;
            if(local) result=Enhance.Local(s);
            else {
                string cli=Enhance.Cli(d.Window);
                target=d;pending=s;
                busy=new System.Threading.CancellationTokenSource(75000);
                hover=-1;tips.SetToolTip(this,null);Position();animate.Start();Invalidate();
                result=await Enhance.Run(cli,s,busy.Token);
                busy.Token.ThrowIfCancellationRequested();
            }
            if(!d.Match(s)) {MessageFor("原稿已变，未替换");return;}
            if(quick && Enhance.Caution(s,result)=="") await Apply(d,s,result,false);
            else Preview(d,s,result);
        } catch(OperationCanceledException) {MessageFor("已停止优化，原文还在");}
        catch(Exception ex) {MessageFor(ex.GetType()==typeof(Exception) || ex is InvalidOperationException && ex.Message.StartsWith("草稿")?ex.Message:"没能更新草稿，请再试一次");}
        finally {
            if(busy!=null) {busy.Dispose();busy=null;}
            animate.Stop();target=null;pending=null;hover=-1;Position();Invalidate();
        }
    }
    async System.Threading.Tasks.Task Apply(Editor.Draft d,string before,string after,bool undo) {
        writing=true;
        try {
            d.Write(before,after);
            if(!undo) {
                history.Remember(d.Key,before,after);
                expires=DateTime.UtcNow.AddMinutes(30);
            }
            await System.Threading.Tasks.Task.Delay(180);
            if(d.Read()!=after) {MessageFor("内容有变化，请检查输入框");return;}
            if(undo) {history.Clear();MessageFor("已恢复最初的草稿");}
        } finally {writing=false;Position();}
    }
}
