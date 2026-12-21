using CircuitResistance.Model;

namespace CircuitResistance.UI;

public partial class MainForm : Form
{
    private readonly Circuit circuit = new();
    private Dictionary<Group, string> groupNames = new();

    private CircuitNode? current;

    private bool suppressEvents;

    public MainForm()
    {
        InitializeComponent();

        cmbKind.SelectedIndex = 0;
        cmbUnit.SelectedIndex = 0;
        txtName.Text = circuit.NextName(ElementKind.Resistor);
        RefreshAll();
    }

    public void LoadExample()
    {
        circuit.LoadExample();
        RefreshAll();
    }

    private void cmbKind_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!suppressEvents)
        {
            txtName.Text = circuit.NextName(SelectedKind);
        }
    }

    private void lstLoose_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is CircuitNode node)
        {
            e.Value = DescribeLoose(node);
        }
    }

    private void lstLoose_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (suppressEvents)
        {
            return;
        }
        if (lstLoose.SelectedItems.Count == 1)
        {
            SetCurrent((CircuitNode)lstLoose.SelectedItem!);
        }
        UpdateButtons();
    }

    private void lstLoose_DoubleClick(object? sender, EventArgs e)
    {
        Connect(ConnectionType.Series);
    }

    private void tree_AfterSelect(object? sender, TreeViewEventArgs e)
    {
        if (suppressEvents || e.Node?.Tag is not CircuitNode node)
        {
            return;
        }
        SetCurrent(node);
        schematic.Highlight = node;
        UpdateButtons();
    }

    private void schematic_NodeClicked(object? sender, CircuitNodeEventArgs e)
    {
        SelectInTree(e.Node);
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        AddElement();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        SaveElement();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        DeleteCurrent();
    }

    private void btnSeries_Click(object? sender, EventArgs e)
    {
        Connect(ConnectionType.Series);
    }

    private void btnParallel_Click(object? sender, EventArgs e)
    {
        Connect(ConnectionType.Parallel);
    }

    private void btnDisconnect_Click(object? sender, EventArgs e)
    {
        DisconnectSelected();
    }

    private void btnToggle_Click(object? sender, EventArgs e)
    {
        ToggleSelected();
    }

    private void btnExample_Click(object? sender, EventArgs e)
    {
        LoadExampleAsk();
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearAsk();
    }

    private ElementKind SelectedKind
    {
        get { return (ElementKind)Math.Max(0, cmbKind.SelectedIndex); }
    }

    private double EditorOhms
    {
        get { return (double)numValue.Value * Units.UnitFactors[Math.Max(0, cmbUnit.SelectedIndex)]; }
    }

    private void AddElement()
    {
        var name = txtName.Text.Trim();
        if (name.Length == 0 || circuit.NameTaken(name))
        {
            name = circuit.NextName(SelectedKind);
        }
        var element = new Element(name, SelectedKind, EditorOhms);
        circuit.Loose.Add(element);
        RefreshAll(selectLoose: new[] { element });
        txtName.Text = circuit.NextName(SelectedKind);
    }

    private void SaveElement()
    {
        if (current is not Element e)
        {
            return;
        }
        var name = txtName.Text.Trim();
        if (name.Length == 0)
        {
            Warn("Вкажіть назву елемента.");
            return;
        }
        if (circuit.NameTaken(name, except: e))
        {
            Warn($"Назва «{name}» вже зайнята іншим елементом.");
            return;
        }
        e.Name = name;
        e.Kind = SelectedKind;
        e.Ohms = EditorOhms;
        RefreshAfterChange(e);
    }

    private void DeleteCurrent()
    {
        if (current == null)
        {
            return;
        }
        var what = current is Element e
            ? $"елемент {e.Name}"
            : $"групу {groupNames.GetValueOrDefault((Group)current, "")} разом з усіма її елементами ({Circuit.Formula(current)})";
        if (MessageBox.Show(this, $"Видалити {what}?", "Видалення",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }
        circuit.Delete(current);
        current = null;
        RefreshAll();
    }

    private void Connect(ConnectionType type)
    {
        var items = lstLoose.SelectedItems.Cast<CircuitNode>().ToList();
        if (items.Count == 0)
        {
            return;
        }
        var target = tree.SelectedNode?.Tag as CircuitNode;
        circuit.Connect(items, target, type);
        CircuitNode show = (CircuitNode?)items[0].Parent ?? items[0];
        RefreshAll(selectTree: show);
    }

    private void DisconnectSelected()
    {
        if (tree.SelectedNode?.Tag is not CircuitNode node)
        {
            return;
        }
        var parent = node.Parent;
        circuit.Disconnect(node);
        RefreshAll(selectTree: parent != null && circuit.Contains(parent) ? parent : null, selectLoose: new[] { node });
    }

    private void ToggleSelected()
    {
        if (tree.SelectedNode?.Tag is not CircuitNode node)
        {
            return;
        }
        var group = node as Group ?? node.Parent;
        if (group == null)
        {
            return;
        }
        circuit.ToggleType(group);
        RefreshAll(selectTree: circuit.Contains(group) ? group : circuit.Root);
    }

    private void LoadExampleAsk()
    {
        if ((circuit.Root != null || circuit.Loose.Count > 0) &&
            MessageBox.Show(this, "Замінити поточне коло прикладом?", "Приклад",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }
        LoadExample();
    }

    private void ClearAsk()
    {
        if (MessageBox.Show(this, "Видалити все коло і всі елементи?", "Очистити",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }
        circuit.Clear();
        current = null;
        RefreshAll();
    }

    private void Warn(string text)
    {
        MessageBox.Show(this, text, "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void SetCurrent(CircuitNode node)
    {
        current = node;
        if (node is Element e)
        {
            suppressEvents = true;
            cmbKind.SelectedIndex = (int)e.Kind;
            txtName.Text = e.Name;
            int unit = Units.BestUnit(e.Ohms);
            cmbUnit.SelectedIndex = unit;
            numValue.Value = (decimal)Math.Min(e.Ohms / Units.UnitFactors[unit], (double)numValue.Maximum);
            suppressEvents = false;
        }
    }

    private void RefreshAfterChange(CircuitNode node)
    {
        if (circuit.Contains(node))
        {
            RefreshAll(selectTree: node);
        }
        else
        {
            RefreshAll(selectLoose: new[] { node });
        }
    }

    private void RefreshAll(CircuitNode? selectTree = null, IEnumerable<CircuitNode>? selectLoose = null)
    {
        suppressEvents = true;
        groupNames = circuit.NameGroups();

        lstLoose.BeginUpdate();
        lstLoose.Items.Clear();
        foreach (var n in circuit.Loose)
        {
            lstLoose.Items.Add(n);
        }
        if (selectLoose != null)
        {
            foreach (var n in selectLoose)
            {
                int i = lstLoose.Items.IndexOf(n);
                if (i >= 0)
                {
                    lstLoose.SetSelected(i, true);
                }
            }
        }
        lstLoose.EndUpdate();

        tree.BeginUpdate();
        tree.Nodes.Clear();
        if (circuit.Root != null)
        {
            var rootNode = MakeTreeNode(circuit.Root);
            rootNode.Text = "Усе коло: " + rootNode.Text;
            tree.Nodes.Add(rootNode);
            tree.ExpandAll();
        }
        tree.EndUpdate();

        var toSelect = selectTree != null ? FindTreeNode(tree.Nodes, selectTree) : null;
        tree.SelectedNode = toSelect ?? (tree.Nodes.Count > 0 ? tree.Nodes[0] : null);
        schematic.SetCircuit(circuit.Root, groupNames);
        schematic.Highlight = tree.SelectedNode?.Tag as CircuitNode;
        suppressEvents = false;

        if (selectLoose?.FirstOrDefault() is { } firstLoose && circuit.Loose.Contains(firstLoose))
        {
            SetCurrent(firstLoose);
        }
        else if (tree.SelectedNode?.Tag is CircuitNode treeNode && selectTree != null)
        {
            SetCurrent(treeNode);
        }
        else if (current != null && !circuit.Contains(current) && !circuit.Loose.Contains(current))
        {
            current = null;
        }

        if (circuit.Root == null)
        {
            lblTotal.Text = "R заг = —";
            txtSteps.Text = "Коло порожнє: між A і B нічого не приєднано.";
        }
        else
        {
            lblTotal.Text = "R заг = " + Units.Ohms(circuit.TotalResistance);
            var lines = new List<string> { "R = " + Circuit.Formula(circuit.Root), "" };
            lines.AddRange(circuit.Explain(groupNames));
            txtSteps.Text = string.Join(Environment.NewLine, lines);
        }

        UpdateButtons();
    }

    private TreeNode MakeTreeNode(CircuitNode node)
    {
        var tn = new TreeNode(DescribeTree(node)) { Tag = node };
        if (node is Group g)
        {
            tn.NodeFont = new Font(tree.Font, FontStyle.Bold);
            tn.ForeColor = g.Type == ConnectionType.Series ? Color.DarkGreen : Color.DarkMagenta;
            tn.ToolTipText = Circuit.Formula(g);
            foreach (var c in g.Children)
            {
                tn.Nodes.Add(MakeTreeNode(c));
            }
        }
        return tn;
    }

    private static TreeNode? FindTreeNode(TreeNodeCollection nodes, CircuitNode target)
    {
        foreach (TreeNode n in nodes)
        {
            if (n.Tag == target)
            {
                return n;
            }
            var found = FindTreeNode(n.Nodes, target);
            if (found != null)
            {
                return found;
            }
        }
        return null;
    }

    private void SelectInTree(CircuitNode node)
    {
        var tn = FindTreeNode(tree.Nodes, node);
        if (tn != null)
        {
            tree.SelectedNode = tn;
            tree.Focus();
        }
    }

    private void UpdateButtons()
    {
        bool looseSelected = lstLoose.SelectedItems.Count > 0;
        var treeSel = tree.SelectedNode?.Tag as CircuitNode;

        btnSeries.Enabled = btnParallel.Enabled = looseSelected;
        btnDisconnect.Enabled = treeSel != null;
        btnToggle.Enabled = treeSel is Group || treeSel?.Parent != null;
        btnSave.Enabled = current is Element;
        btnDelete.Enabled = current != null;
        btnClear.Enabled = circuit.Root != null || circuit.Loose.Count > 0;

        lblTarget.Text = circuit.Root == null
            ? "Коло порожнє — вибране стане першою частиною кола."
            : "Приєднати до: " + (treeSel == null || treeSel == circuit.Root ? "усього кола" : ShortName(treeSel));
    }

    private string ShortName(CircuitNode node)
    {
        if (node is Element e)
        {
            return e.Name;
        }
        return groupNames.GetValueOrDefault((Group)node, "група");
    }

    private string DescribeTree(CircuitNode node)
    {
        if (node is Element e)
        {
            return $"{e.Name} — {Units.Ohms(e.Ohms)}  ({Units.KindName(e.Kind).ToLower()})";
        }
        var g = (Group)node;
        var sign = g.Type == ConnectionType.Series ? "+" : "||";
        return $"{ShortName(g)} [{sign}] {Units.ConnectionName(g.Type)} — {Units.Ohms(g.Resistance)}";
    }

    private string DescribeLoose(CircuitNode node)
    {
        if (node is Element e)
        {
            return $"{e.Name} — {Units.Ohms(e.Ohms)}  ({Units.KindName(e.Kind).ToLower()})";
        }
        return $"{ShortName(node)}: {Circuit.Formula(node)} — {Units.Ohms(node.Resistance)}";
    }
}
