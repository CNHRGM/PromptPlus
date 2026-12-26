using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

sealed partial class PromptBar {
    // Keep the native editor in plain-text mode even when pasting from a web page.
    sealed class ReviewBox : RichTextBox {
        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr handle,int msg,IntPtr wParam,IntPtr lParam);
        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            if(TextLength==0) SendMessage(Handle,0x459,(IntPtr)1,IntPtr.Zero); // EM_SETTEXTMODE, TM_PLAINTEXT
        }
    }

    readonly ReviewBox box=new ReviewBox {
        Visible=false,BorderStyle=BorderStyle.None,Multiline=true,WordWrap=true,
        ScrollBars=RichTextBoxScrollBars.Vertical,DetectUrls=false,AcceptsTab=false,
        Cursor=Cursors.IBeam,AccessibleName="编辑优化后的提示词",
        BackColor=Color.FromArgb(242,245,255),MaxLength=0
    };
    Font editorFont;
    string edited="";
    bool returning;
    bool Changed {get {return edited!=candidate;}}
    bool CanUse {get {return !String.IsNullOrWhiteSpace(edited) && edited.Length<=24000;}}

    const int NoActivate=0x08000000;
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]
    static extern int GetStyle(IntPtr hwnd,int index);
    [DllImport("user32.dll",EntryPoint="SetWindowLongW")]
    static extern int SetStyle(IntPtr hwnd,int index,int value);
    void EnableReviewFocus(bool enabled) {
        if(!IsHandleCreated) return;
        int exStyle=GetStyle(Handle,-20);
        SetStyle(Handle,-20,enabled?exStyle & ~NoActivate:exStyle | NoActivate);
    }

    void InitEditor() {
        box.ForeColor=ink;
        Controls.Add(box);
        box.TextChanged+=delegate {
            if(!Reviewing) return;
            edited=Editor.Draft.Normalize(box.Text);
            warning=String.IsNullOrWhiteSpace(edited)?"写点内容后，就可以填回 Codex 了。":
                    edited.Length>24000?"内容超过 24000 个字符，请精简后再用。":
                    Enhance.Caution(original,edited);
            Invalidate();
        };
        box.GotFocus+=delegate {Invalidate();};
        box.LostFocus+=delegate {Invalidate();};
    }

    void LoadEditor() {
        box.Text=candidate;
        box.Select(0,0);
        box.ClearUndo();
        edited=candidate;
        box.Visible=true;
    }

    void LayoutEditor() {
        if(editorFont==null || Math.Abs(editorFont.Size-14*scale)>.1f) {
            var previous=editorFont;
            box.Font=editorFont=Face(14*scale,false);
            if(previous!=null) previous.Dispose();
        }
        box.SetBounds((int)(36*scale),(int)((ha+162)*scale),
                      (int)((w-72)*scale),(int)(hb*scale));
    }

    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr window);

    // Only return from this preview to the exact editor that started the request.
    async Task<bool> ReturnToDraft(Editor.Draft draft,string before) {
        var foreground=Editor.GetForegroundWindow();
        if(foreground==Handle) {
            SetForegroundWindow(draft.Window);
            for(int i=0;i<10;i++) {
                await Task.Delay(35);
                foreground=Editor.GetForegroundWindow();
                if(foreground!=Handle && foreground!=draft.Window) return false;
                if(foreground==draft.Window && draft.Match(before)) return true;
            }
            return false;
        }
        return foreground==draft.Window && draft.Match(before);
    }
}
