using System.ComponentModel;
using CircuitResistance.Model;

namespace CircuitResistance.UI;

public sealed class SchematicPanel : Panel
{
    private CircuitNode? root;
    private Dictionary<Group, string> groupNames = new();
    private CircuitNode? highlight;

    public SchematicPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        AutoScroll = true;
        BackColor = Color.White;
    }

    [Category("Action"), Description("Користувач клікнув на елемент або групу на схемі.")]
    public event EventHandler<CircuitNodeEventArgs>? NodeClicked;

    public void SetCircuit(CircuitNode? newRoot, Dictionary<Group, string> names)
    {
        root = newRoot;
        groupNames = names;
        AutoScrollMinSize = SchematicRenderer.CanvasSize(root);
        Invalidate();
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CircuitNode? Highlight
    {
        get { return highlight; }
        set
        {
            highlight = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);
        SchematicRenderer.Draw(e.Graphics, root, groupNames, highlight, ClientSize);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        Focus();
        var p = new PointF(e.X - AutoScrollPosition.X, e.Y - AutoScrollPosition.Y);
        var hit = SchematicRenderer.HitTest(SchematicRenderer.Layout(root), p);
        if (hit != null)
        {
            NodeClicked?.Invoke(this, new CircuitNodeEventArgs(hit));
        }
    }
}
