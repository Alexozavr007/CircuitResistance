using System.Drawing.Drawing2D;
using CircuitResistance.Model;

namespace CircuitResistance.UI;

public static class SchematicRenderer
{
    private const float ElemW = 130, ElemH = 74;
    private const float PadX = 10, PadY = 18;
    private const float SeriesGap = 24;
    private const float ParallelGap = 10;
    private const float RailPad = 24;
    private const float Margin = 30, TermLen = 40;

    private static readonly Font NameFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    private static readonly Font ValueFont = new("Segoe UI", 9f);
    private static readonly Font GroupFont = new("Segoe UI", 8.5f, FontStyle.Italic);
    private static readonly StringFormat Center = new() { Alignment = StringAlignment.Center };

    public static SizeF Measure(CircuitNode node) // частини стоять у ряд - ширини додаються, висота береться найбільша.
    {
        if (node is not Group g || g.Children.Count == 0)
        {
            return new SizeF(ElemW, ElemH);
        }

        float sumWidth = 0, sumHeight = 0;
        float maxWidth = 0, maxHeight = 0;
        foreach (var child in g.Children)
        {
            var size = Measure(child);
            sumWidth += size.Width;
            sumHeight += size.Height;
            maxWidth = Math.Max(maxWidth, size.Width);
            maxHeight = Math.Max(maxHeight, size.Height);
        }
        int gaps = g.Children.Count - 1;

        if (g.Type == ConnectionType.Series)
        {
            return new SizeF(
                sumWidth + SeriesGap * gaps + 2 * PadX,
                maxHeight + 2 * PadY);
        }
        return new SizeF(
            maxWidth + 2 * RailPad + 2 * PadX,
            sumHeight + ParallelGap * gaps + 2 * PadY);
    }

    public static Dictionary<CircuitNode, RectangleF> Layout(CircuitNode? root)
    {
        var boxes = new Dictionary<CircuitNode, RectangleF>();
        if (root != null)
        {
            Place(root, Margin + TermLen, Margin, boxes);
        }
        return boxes;
    }

    private static void Place(CircuitNode node, float x, float y, Dictionary<CircuitNode, RectangleF> boxes)
    {
        var size = Measure(node);
        boxes[node] = new RectangleF(x, y, size.Width, size.Height);
        if (node is not Group g)
        {
            return;
        }
        if (g.Type == ConnectionType.Series)
        {
            float mid = y + size.Height / 2, cx = x + PadX;
            foreach (var c in g.Children)
            {
                var cs = Measure(c);
                Place(c, cx, mid - cs.Height / 2, boxes);
                cx += cs.Width + SeriesGap;
            }
        }
        else
        {
            float cy = y + PadY;
            foreach (var c in g.Children)
            {
                var cs = Measure(c);
                Place(c, x + PadX + RailPad, cy, boxes);
                cy += cs.Height + ParallelGap;
            }
        }
    }

    public static Size CanvasSize(CircuitNode? root)
    {
        if (root == null)
        {
            return Size.Empty;
        }
        var s = Measure(root);
        return new Size((int)(s.Width + 2 * TermLen + 2 * Margin), (int)(s.Height + 2 * Margin));
    }

    public static CircuitNode? HitTest(Dictionary<CircuitNode, RectangleF> boxes, PointF p)
    {
        CircuitNode? best = null;
        float bestArea = float.MaxValue;
        foreach (var pair in boxes)
        {
            var box = pair.Value;
            float area = box.Width * box.Height;
            if (box.Contains(p) && area < bestArea)
            {
                best = pair.Key;
                bestArea = area;
            }
        }
        return best;
    }

    public static void Draw(Graphics gr, CircuitNode? root, Dictionary<Group, string> groupNames,
                            CircuitNode? highlight, Size clientSize)
    {
        gr.SmoothingMode = SmoothingMode.AntiAlias;
        gr.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        if (root == null)
        {
            using var hint = new Font("Segoe UI", 11f);
            gr.DrawString("Коло порожнє.\nДодайте елементи і приєднайте їх кнопками «Приєднати…».",
                hint, Brushes.Gray, new RectangleF(20, 20, Math.Max(300, clientSize.Width - 40), 80));
            return;
        }

        var boxes = Layout(root);
        var rootBox = boxes[root];
        float mid = rootBox.Top + rootBox.Height / 2;

        using var wire = new Pen(Color.Black, 2f);
        float ax = rootBox.Left - TermLen, bx = rootBox.Right + TermLen;
        gr.DrawLine(wire, ax, mid, rootBox.Left, mid);
        gr.DrawLine(wire, rootBox.Right, mid, bx, mid);
        DrawTerminal(gr, ax, mid, "A");
        DrawTerminal(gr, bx, mid, "B");

        DrawNode(gr, root, boxes, groupNames, highlight, wire);
    }

    private static void DrawTerminal(Graphics gr, float x, float y, string label)
    {
        gr.FillEllipse(Brushes.White, x - 6, y - 6, 12, 12);
        using var pen = new Pen(Color.Black, 2f);
        gr.DrawEllipse(pen, x - 6, y - 6, 12, 12);
        gr.DrawString(label, NameFont, Brushes.Black, x - 6, y - 28);
    }

    private static void DrawNode(Graphics gr, CircuitNode node, Dictionary<CircuitNode, RectangleF> boxes,
                                 Dictionary<Group, string> groupNames, CircuitNode? highlight, Pen wire)
    {
        var box = boxes[node];
        bool selected = node == highlight;
        if (selected)
        {
            using var fill = new SolidBrush(Color.FromArgb(60, 30, 144, 255));
            gr.FillRectangle(fill, box);
        }

        if (node is Element e)
        {
            DrawElement(gr, e, box, selected);
            return;
        }

        var g = (Group)node;
        float mid = box.Top + box.Height / 2;

        using (var frame = new Pen(selected ? Color.DodgerBlue : Color.Silver, 1f) { DashStyle = DashStyle.Dash })
        {
            gr.DrawRectangle(frame, box.X, box.Y, box.Width, box.Height);
        }
        var tag = (groupNames.TryGetValue(g, out var n) ? n : "Г") +
                  (g.Type == ConnectionType.Series ? " · послідовно" : " · паралельно");
        gr.DrawString(tag, GroupFont, selected ? Brushes.DodgerBlue : Brushes.Gray, box.X + 3, box.Y + 1);

        if (g.Type == ConnectionType.Series)
        {
            float x = box.Left;
            gr.DrawLine(wire, box.Left, mid, box.Left + PadX, mid);
            for (int i = 0; i < g.Children.Count; i++)
            {
                var cb = boxes[g.Children[i]];
                if (i > 0)
                {
                    gr.DrawLine(wire, x, mid, cb.Left, mid);
                }
                x = cb.Right;
            }
            gr.DrawLine(wire, x, mid, box.Right, mid);
        }
        else
        {
            float xl = box.Left + PadX + RailPad / 2, xr = box.Right - PadX - RailPad / 2;
            float first = Mid(boxes[g.Children[0]]), last = Mid(boxes[g.Children[^1]]);
            gr.DrawLine(wire, box.Left, mid, xl, mid);
            gr.DrawLine(wire, xr, mid, box.Right, mid);
            gr.DrawLine(wire, xl, Math.Min(first, mid), xl, Math.Max(last, mid));
            gr.DrawLine(wire, xr, Math.Min(first, mid), xr, Math.Max(last, mid));
            foreach (var c in g.Children)
            {
                var cb = boxes[c];
                float cm = Mid(cb);
                gr.DrawLine(wire, xl, cm, cb.Left, cm);
                gr.DrawLine(wire, cb.Right, cm, xr, cm);
                Dot(gr, xl, cm);
                Dot(gr, xr, cm);
            }
        }

        foreach (var c in g.Children)
        {
            DrawNode(gr, c, boxes, groupNames, highlight, wire);
        }
    }

    private static float Mid(RectangleF r)
    {
        return r.Top + r.Height / 2;
    }

    private static void Dot(Graphics gr, float x, float y)
    {
        gr.FillEllipse(Brushes.Black, x - 4, y - 4, 8, 8);
    }

    private static void DrawElement(Graphics gr, Element e, RectangleF box, bool selected)
    {
        float mid = Mid(box), cx = box.Left + box.Width / 2;
        using var pen = new Pen(selected ? Color.DodgerBlue : Color.Black, 2f);

        gr.DrawString(e.Name, NameFont, Brushes.Black, new RectangleF(box.Left, box.Top + 1, box.Width, 18), Center);
        gr.DrawString(Units.Ohms(e.Ohms), ValueFont, Brushes.DimGray,
            new RectangleF(box.Left, box.Bottom - 19, box.Width, 18), Center);

        if (e.Kind == ElementKind.Lamp)
        {
            const float r = 15;
            gr.DrawLine(pen, box.Left, mid, cx - r, mid);
            gr.DrawLine(pen, cx + r, mid, box.Right, mid);
            gr.FillEllipse(Brushes.White, cx - r, mid - r, 2 * r, 2 * r);
            gr.DrawEllipse(pen, cx - r, mid - r, 2 * r, 2 * r);
            float d = r * 0.707f;
            gr.DrawLine(pen, cx - d, mid - d, cx + d, mid + d);
            gr.DrawLine(pen, cx - d, mid + d, cx + d, mid - d);
            return;
        }

        const float w = 60, h = 22;
        var body = new RectangleF(cx - w / 2, mid - h / 2, w, h);
        gr.DrawLine(pen, box.Left, mid, body.Left, mid);
        gr.DrawLine(pen, body.Right, mid, box.Right, mid);
        gr.FillRectangle(Brushes.White, body);
        gr.DrawRectangle(pen, body.X, body.Y, body.Width, body.Height);

        if (e.Kind == ElementKind.Heater)
        {
            for (int i = 1; i <= 3; i++)
            {
                float x = body.Left + body.Width * i / 4;
                gr.DrawLine(pen, x, body.Top, x, body.Bottom);
            }
        }
        else if (e.Kind == ElementKind.Rheostat)
        {
            using var arrow = new Pen(pen.Color, 1.6f) { CustomEndCap = new AdjustableArrowCap(4, 5) };
            gr.DrawLine(arrow, body.Left - 6, body.Bottom + 7, body.Right + 6, body.Top - 7);
        }
    }
}
