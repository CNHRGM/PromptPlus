using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Automation;
using AE=System.Windows.Automation.AutomationElement;

// All coordinates are physical screen pixels, including on secondary monitors.
internal static class ComposerDock {
    internal static Rectangle Pixels(System.Windows.Rect r) {
        return r.IsEmpty ? Rectangle.Empty : Rectangle.FromLTRB((int)Math.Floor(r.Left),(int)Math.Floor(r.Top),
            (int)Math.Ceiling(r.Right),(int)Math.Ceiling(r.Bottom));
    }

    internal static Rectangle Place(Rectangle field,Rectangle model,Rectangle area,List<Rectangle> occupied,bool undo) {
        int size=model.Height;
        if(size<18 || size>128 || model.Width<size || model.Top<field.Bottom-2 ||
           model.Top>field.Bottom+size || !area.Contains(model)) return Rectangle.Empty;
        int gap=Math.Max(4,size/5), width=size*(undo?2:1);
        var slot=new Rectangle(model.Left-gap-width,model.Top,width,size);
        var padded=Rectangle.Inflate(slot,gap/2,0);
        if(padded.Left<field.Left || !area.Contains(padded)) return Rectangle.Empty;
        foreach(var item in occupied)
            if(padded.IntersectsWith(item)) return Rectangle.Empty;
        return slot;
    }

    static bool IsModel(string name) {
        return name!=null && (name.Contains("模型") || name.IndexOf("model",StringComparison.OrdinalIgnoreCase)>=0 ||
            name.TrimStart().StartsWith("GPT",StringComparison.OrdinalIgnoreCase));
    }

    internal static Rectangle Find(Editor.Draft draft,Rectangle field,Rectangle area,bool undo,out Color background) {
        background=Color.Empty;
        try {
            var parent=TreeWalker.ControlViewWalker.GetParent(draft.Field);
            if(parent==null) return Rectangle.Empty;
            area.Intersect(Pixels(parent.Current.BoundingRectangle));
            var request=new CacheRequest();
            request.Add(AE.BoundingRectangleProperty);
            request.Add(AE.ControlTypeProperty);
            request.Add(AE.IsOffscreenProperty);
            var occupied=new List<Rectangle>();
            var model=Rectangle.Empty;
            AutomationElementCollection items;
            using(request.Activate()) items=parent.FindAll(TreeScope.Descendants,Condition.TrueCondition);
            foreach(AE item in items) {
                var info=item.Cached;
                if(info.IsOffscreen) continue;
                var rect=Pixels(info.BoundingRectangle);
                if(rect.IsEmpty || rect.Bottom<=field.Bottom) continue;
                occupied.Add(rect);
                if(info.ControlType!=ControlType.Button || rect.Top<field.Bottom-2 || !IsModel(item.Current.Name)) continue;
                if(!model.IsEmpty) return Rectangle.Empty;
                model=rect;
            }
            var result=Place(field,model,area,occupied,undo);
            if(!result.IsEmpty) background=Sample(draft.Window,new Point((result.Right+model.Left)/2,model.Top+model.Height/2));
            return result;
        } catch(ElementNotAvailableException) {return Rectangle.Empty;}
          catch(InvalidOperationException) {return Rectangle.Empty;}
          catch(COMException) {return Rectangle.Empty;}
    }

    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point pt);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr hwnd,uint flags);
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hwnd,IntPtr dc);
    [DllImport("gdi32.dll")] static extern uint GetPixel(IntPtr dc,int x,int y);

    // Read only one pixel in the gap, outside our own window. Never sample another app.
    static Color Sample(IntPtr window,Point pt) {
        if(GetAncestor(WindowFromPoint(pt),2)!=window) return Color.Empty;
        var dc=GetDC(IntPtr.Zero);
        if(dc==IntPtr.Zero) return Color.Empty;
        try {
            uint rgb=GetPixel(dc,pt.X,pt.Y);
            return rgb==UInt32.MaxValue ? Color.Empty : ColorTranslator.FromWin32((int)rgb);
        } finally {ReleaseDC(IntPtr.Zero,dc);}
    }
}
