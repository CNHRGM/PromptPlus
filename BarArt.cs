using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

sealed partial class PromptBar {
    float scale=1,w,h,ha,hb,offsetA,maxA;
    int hover=-1;
    readonly Color ink=Color.FromArgb(24,34,53),sub=Color.FromArgb(100,113,137),
        teal=Color.FromArgb(65,95,237),violet=Color.FromArgb(119,77,232),
        line=Color.FromArgb(215,222,237),wash=Color.FromArgb(240,244,255);
    static GraphicsPath Box(float x,float y,float width,float height,float r) {
        var p=new GraphicsPath();
        float t=r*2;
        p.AddArc(x,y,t,t,180,90);p.AddArc(x+width-t,y,t,t,270,90);
        p.AddArc(x+width-t,y+height-t,t,t,0,90);p.AddArc(x,y+height-t,t,t,90,90);
        p.CloseFigure();return p;
    }
    static void Tile(Graphics g,float x,float y,float width,float height,float r,Color c,Color edge) {
        using(var p=Box(x,y,width,height,r))
        using(var brush=new SolidBrush(c))
        using(var pen=new Pen(edge,1)) {
            g.FillPath(brush,p);if(edge.A>0) g.DrawPath(pen,p);
        }
    }
    static void Star(Graphics g,Brush b,float x,float y,float r) {
        using(var p=new GraphicsPath()) {
            for(int i=0;i<4;i++) {
                double a=i*Math.PI/2;
                float u=(float)Math.Cos(a)*r,v=(float)Math.Sin(a)*r;
                p.AddBezier(x+u,y+v,x+.25f*u,y+.25f*v,x-.25f*v,y+.25f*u,x-v,y+u);
            }
            g.FillPath(b,p);
        }
    }
    static Font Face(float size,bool bold) {
        return new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
    }
    static void Txt(Graphics g,string s,Color c,float x,float y,float width,float height,float size,bool bold=false,StringAlignment align=StringAlignment.Near) {
        using(var f=Face(size,bold))
        using(var b=new SolidBrush(c))
        using(var fmt=new StringFormat{Alignment=align,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter})
            g.DrawString(s,f,b,new RectangleF(x,y,width,height),fmt);
    }
    static void Cross(Graphics g,float x,float y,float r,Color c) {
        using(var p=new Pen(c,1.5f){StartCap=LineCap.Round,EndCap=LineCap.Round}) {
            g.DrawLine(p,x-r,y-r,x+r,y+r);g.DrawLine(p,x+r,y-r,x-r,y+r);
        }
    }
    void Fit(float zoom,double roomW,double roomH) {
        scale=zoom;
        if(Reviewing) {
            w=Math.Min(520,Math.Max(320,(float)roomW/zoom-26));
            float room=Math.Max(120,Math.Min(408,(float)roomH/zoom-276));
            using(var b=new Bitmap(1,1))
            using(var g=Graphics.FromImage(b))
            using(var f=Face(14,false)) {
                float a=g.MeasureString(original,f,(int)(w-78)).Height+8;
                float bSize=g.MeasureString(candidate,f,(int)(w-78)).Height+8;
                ha=Math.Max(32,Math.Min(a,room*.33f));
                hb=Math.Max(80,Math.Min(Math.Max(132,bSize+28),room-ha));
                maxA=Math.Max(0,a-ha);
            }
            h=ha+hb+272;
            LayoutEditor();
        } else { w=note!=""?232:busy!=null?124:history.Initial!=null?108:74;h=36; }
        int width=(int)Math.Round(w*scale),height=(int)Math.Round(h*scale);
        if(Width==width && Height==height) return;
        Size=new Size(width,height);
        using(var p=Box(0,0,width,height,(Reviewing?16:17)*scale)) {
            var old=Region;Region=new Region(p);if(old!=null)old.Dispose();
        }
    }
    void Stars(Graphics g,float x,float y,bool disabled) {
        using(var shine=new LinearGradientBrush(new PointF(x-9,y+6),new PointF(x+9,y-6),disabled?Color.LightSlateGray:teal,disabled?Color.Silver:violet)) {
            Star(g,shine,x-1.5f,y+1,10);Star(g,shine,x+6,y-6,4.5f);
            Star(g,shine,x+7,y+7,2.7f);
        }
    }
    protected override void OnPaint(PaintEventArgs e) {
        var g=e.Graphics;
        g.Clear(Color.White);g.SmoothingMode=SmoothingMode.AntiAlias;
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.ScaleTransform(scale,scale);
        Tile(g,.65f,.65f,w-1.3f,h-1.3f,Reviewing?16:17,Color.White,line);
        if(Reviewing) {DrawReview(g);return;}
        if(note!="") {Txt(g,note,ink,5,0,w-10,35,12,false,StringAlignment.Center);return;}
        if(busy!=null) {
            using(var p=new Pen(teal,2){StartCap=LineCap.Round,EndCap=LineCap.Round})
                g.DrawArc(p,12,10,16,16,(Environment.TickCount&65535)*.38f,255);
            Txt(g,"优化中",teal,36,0,53,35,13,true);
            Cross(g,103,18,4,hover==0?ink:sub);return;
        }
        if(hover==0 && !empty) Tile(g,4,4,32,28,13,wash,Color.Transparent);
        Stars(g,20,18,empty);
        if(local) using(var dot=new SolidBrush(Color.SeaGreen)) g.FillEllipse(dot,28,24,5,5);
        if(history.Initial!=null) {
            if(hover==1) Tile(g,38,4,30,28,13,wash,Color.Transparent);
            using(var p=new Pen(hover==1?teal:sub,1.65f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round}) {
                g.DrawLines(p,new PointF[]{new PointF(50,10),new PointF(46,14),new PointF(50,18)});
                g.DrawBezier(p,47,14,63,11,64,25,50,24);
            }
        }
        using(var pen=new Pen(line))g.DrawLine(pen,w-35,11,w-35,25);
        using(var b=new SolidBrush(hover==2?teal:sub))
            for(int i=-1;i<2;i++)g.FillEllipse(b,w-19.5f+i*5,16.4f,3.2f,3.2f);
    }
    void DrawReview(Graphics g) {
        Tile(g,20,16,34,34,10,wash,Color.Transparent);Stars(g,37,33,false);
        Txt(g,"优化提示词",ink,64,15,w-125,34,17,true);
        if(hover==2)Tile(g,w-50,16,32,32,10,wash,Color.Transparent);
        Cross(g,w-34,32,5,sub);
        DrawOriginal(g,65,ha,original,offsetA,maxA);
        float y=ha+126;
        Tile(g,20,y,w-40,hb+48,12,box.BackColor,box.Focused?teal:Color.FromArgb(209,219,255));
        Txt(g,Changed?"优化后  ·  已编辑":"优化后  ·  可直接编辑",teal,34,y+8,w-145,23,12,true);
        Txt(g,edited.Length+" 字",sub,w-127,y+8,91,23,11,false,StringAlignment.Far);
        string hint=box.Focused?"按 Enter 换行，改好后点「用这一版」。":"点击上方文字即可修改，填回后由你发送。";
        Txt(g,warning==""?hint:warning,warning==""?sub:Color.FromArgb(163,94,16),22,h-95,w-44,23,12);
        if(hover==1)Tile(g,15,h-55,100,36,9,wash,Color.Transparent);
        using(var p=new Pen(teal,1.5f){EndCap=LineCap.ArrowAnchor})
            g.DrawArc(p,24,h-44,14,14,-35,303);
        Txt(g,Changed?"恢复优化稿":"重新优化",teal,45,h-56,72,36,13);
        Tile(g,w-211,h-55,86,36,10,hover==2?wash:Color.White,line);
        Txt(g,"保留原文",ink,w-211,h-56,86,36,13,false,StringAlignment.Center);
        using(var path=Box(w-115,h-55,95,36,10))
        using(var grad=new LinearGradientBrush(new PointF(w-115,0),new PointF(w-20,0),CanUse?(hover==0?Color.RoyalBlue:teal):Color.SlateGray,CanUse?violet:Color.SlateGray))g.FillPath(grad,path);
        using(var pen=new Pen(Color.White,1.75f){LineJoin=LineJoin.Round})
            g.DrawLines(pen,new PointF[]{new PointF(w-104,h-37),new PointF(w-100,h-33),new PointF(w-92,h-41)});
        Txt(g,"用这一版",Color.White,w-86,h-56,65,36,13,true);
    }
    void DrawOriginal(Graphics g,float y,float size,string text,float offset,float max) {
        Tile(g,20,y,w-40,size+48,12,Color.FromArgb(246,248,251),Color.Transparent);
        Txt(g,"你的原文",sub,34,y+8,80,23,12,true);
        string info=text.Length+" 字";
        Txt(g,info,sub,110,y+8,w-146-(max>0?56:0),23,11,false,StringAlignment.Far);
        if(max>0) {
            for(int i=0;i<2;i++) {
                float x=w-73+26*i;int sign=i==0?1:-1;
                using(var p=new Pen((i==0?offset<=0:offset>=max)?line:teal,1.6f))
                    g.DrawLines(p,new PointF[]{new PointF(x-4,y+19+2*sign),new PointF(x,y+19-2*sign),new PointF(x+4,y+19+2*sign)});
            }
            Tile(g,w-28,y+35+(size-14)*offset/max,3,14,1,Color.FromArgb(176,190,227),Color.Transparent);
        }
        var saved=g.Save();g.SetClip(new RectangleF(34,y+34,w-68,size));
        using(var f=Face(14,false))
        using(var b=new SolidBrush(Color.FromArgb(74,87,110)))
        using(var fmt=new StringFormat{FormatFlags=StringFormatFlags.NoClip})
            g.DrawString(text,f,b,new RectangleF(34,y+35-offset,w-78,1000000),fmt);
        g.Restore(saved);
    }
    int Hit(Point p) {
        float x=p.X/scale,y=p.Y/scale;
        if(Reviewing) {
            if(y<55 && x>w-55) return 2;
            if(y>=h-60 && y<=h-14) return x>w-118?0:x>w-216?2:x<116?1:-1;
            if(x>w-90 && x<w-24) {
                if(y>=65 && y<100 && maxA>0) return x<w-60?4:5;
            }
            return -1;
        }
        if(busy!=null || note!="") return 0;
        return x>w-35?2:x<38?0:1;
    }
    void ScrollOriginal(int step) {
        offsetA=Math.Max(0,Math.Min(maxA,offsetA+Math.Max(20,ha-24)*step));
        Invalidate();
    }
    protected override void OnMouseWheel(MouseEventArgs e) {
        if(Reviewing && e.Y/scale<ha+119) ScrollOriginal(e.Delta<0?1:-1);
    }
    protected override void OnMouseMove(MouseEventArgs e) {
        int n=Hit(e.Location);
        Cursor=(n<0 || Reviewing && n==0 && !CanUse || !Reviewing && empty && n==0)?Cursors.Default:Cursors.Hand;
        if(n==hover)return;
        hover=n;Invalidate();
        tips.SetToolTip(this,Reviewing?null:n==2?"优化设置":n==1?"还原最初的草稿":busy!=null?"停止优化":empty?"先输入提示词":local?"离线整理提示词":quick?"优化后直接填入":"优化提示词，先预览再编辑");
    }
    protected override void OnMouseLeave(EventArgs e) {hover=-1;Invalidate();}
}
