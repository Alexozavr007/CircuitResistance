namespace CircuitResistance.Model;

public sealed class Circuit
{
    public CircuitNode? Root { get; private set; }

    public List<CircuitNode> Loose { get; } = new();

    public double TotalResistance
    {
        get
        {
            if (Root == null)
            {
                return double.NaN;
            }
            return Root.Resistance;
        }
    }

    public void Connect(IList<CircuitNode> items, CircuitNode? target, ConnectionType type)
    {
        var available = new List<CircuitNode>();
        foreach (var item in items)
        {
            if (Loose.Contains(item))
            {
                available.Add(item);
            }
        }
        items = available;

        if (items.Count == 0)
        {
            return;
        }
        foreach (var item in items)
        {
            Loose.Remove(item);
        }

        if (Root == null)
        {
            Root = items.Count == 1 ? items[0] : new Group(type, items);
        }
        else
        {
            target ??= Root; // якщо нічого не вибрано, то тоді додаєм до всього кола

            if (target is Group g && g.Type == type) // якщо ціль група і такого ж типу 
            {
                foreach (var item in items)
                {
                    g.Add(item);
                }
            }
            else if (target.Parent is Group p && p.Type == type)
            {
                int index = p.IndexOf(target);
                foreach (var item in items)
                {
                    p.Insert(++index, item);
                }
            }
            else
            {
                var parent = target.Parent;
                int index = parent?.IndexOf(target) ?? -1;
                parent?.Remove(target);
                
                var parts = new List<CircuitNode>();
                parts.Add(target);
                parts.AddRange(items);

                var newGroup = new Group(type, parts);

                if (parent == null)
                {
                    Root = newGroup;
                }
                else
                {
                    parent.Insert(index, newGroup);
                }
            }
        }
        Normalize();
    }

    public void Disconnect(CircuitNode node)
    {
        if (node == Root)
        {
            Root = null;
        }
        else if (node.Parent != null && Contains(node))
        {
            node.Parent.Remove(node);
        }
        else
        {
            return;
        }
        Loose.Add(node);
        Normalize();
    }

    public void ToggleType(Group group)
    {
        group.Type = group.Type == ConnectionType.Series ? ConnectionType.Parallel : ConnectionType.Series;
        Normalize();
    }

    public void Delete(CircuitNode node)
    {
        if (Contains(node))
        {
            Disconnect(node);
        }
        Loose.Remove(node);
        Normalize();
    }

    public void Clear()
    {
        Root = null;
        Loose.Clear();
    }

    public void LoadExample()
    {
        Clear();
        var r1 = new Element("R1", ElementKind.Resistor, 100);
        var r2 = new Element("R2", ElementKind.Resistor, 200);
        var hl1 = new Element("HL1", ElementKind.Lamp, 300);
        var rp1 = new Element("RP1", ElementKind.Rheostat, 50);
        var ek1 = new Element("EK1", ElementKind.Heater, 150);
        var r3 = new Element("R3", ElementKind.Resistor, 200);
        Root = new Group(ConnectionType.Series, new CircuitNode[]
        {
            r1,
            new Group(ConnectionType.Parallel, new CircuitNode[] { r2, hl1 }),
            new Group(ConnectionType.Parallel, new CircuitNode[]
            {
                new Group(ConnectionType.Series, new CircuitNode[] { rp1, ek1 }),
                r3
            })
        });
        Loose.Add(new Element("R4", ElementKind.Resistor, 1000));
    }

    public bool Contains(CircuitNode node)
    {
        var n = node;
        while (n.Parent != null)
        {
            n = n.Parent;
        }
        return n == Root;
    }

    public List<Element> AllElements()
    {
        var result = new List<Element>();
        if (Root != null)
        {
            CollectElements(Root, result);
        }
        foreach (var node in Loose)
        {
            CollectElements(node, result);
        }
        return result;
    }

    private static void CollectElements(CircuitNode node, List<Element> result)
    {
        if (node is Element e)
        {
            result.Add(e);
        }
        else if (node is Group g)
        {
            foreach (var child in g.Children)
            {
                CollectElements(child, result);
            }
        }
    }

    public string NextName(ElementKind kind)
    {
        var prefix = Units.KindPrefix(kind);
        int n = 1;
        while (NameTaken(prefix + n))
        {
            n++;
        }
        return prefix + n;
    }

    public bool NameTaken(string name, Element? except = null)
    {
        foreach (var e in AllElements())
        {
            if (e != except && string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    private void Normalize()
    {
        Root = NormalizeNode(Root);
        if (Root != null)
        {
            Root.Parent = null;
        }
        for (int i = Loose.Count - 1; i >= 0; i--)
        {
            var n = NormalizeNode(Loose[i]);
            if (n == null)
            {
                Loose.RemoveAt(i);
            }
            else
            {
                n.Parent = null;
                Loose[i] = n;
            }
        }
    }

    private static CircuitNode? NormalizeNode(CircuitNode? node)
    {
        if (node is not Group g) // node може бути елементом а в елемента дітей немає
        {
            return node;
        }
        var result = new List<CircuitNode>();
        foreach (var child in g.Children.ToList())
        {
            var n = NormalizeNode(child);
            if (n is Group cg && cg.Type == g.Type)
            {
                result.AddRange(cg.Children);
            }
            else if (n != null)
            {
                result.Add(n);
            }
        }
        if (result.Count == 0)
        {
            return null;
        }
        if (result.Count == 1)
        {
            return result[0];
        }
        g.SetChildren(result);
        return g;
    }

    public Dictionary<Group, string> NameGroups()
    {
        var names = new Dictionary<Group, string>();
        void Walk(CircuitNode n)
        {
            if (n is Group g)
            {
                foreach (var c in g.Children)
                {
                    Walk(c);
                }
                names[g] = "Г" + (names.Count + 1);
            }
        }
        if (Root != null)
        {
            Walk(Root);
        }
        foreach (var n in Loose)
        {
            Walk(n);
        }
        return names;
    }

    public static string Formula(CircuitNode node, bool top = true)
    {
        if (node is Element e)
        {
            return e.Name;
        }
        var g = (Group)node;
        var sep = g.Type == ConnectionType.Series ? " + " : " || ";
        var parts = new List<string>();
        foreach (var child in g.Children)
        {
            parts.Add(Formula(child, false));
        }
        var text = string.Join(sep, parts);
        return top ? text : "(" + text + ")";
    }

    public List<string> Explain(Dictionary<Group, string> names)
    {
        var lines = new List<string>();
        if (Root == null)
        {
            return lines;
        }

        string NameOf(CircuitNode c)
        {
            if (c is Element e)
            {
                return e.Name;
            }
            return names[(Group)c];
        }

        void Walk(CircuitNode n)
        {
            if (n is not Group g)
            {
                return;
            }
            foreach (var c in g.Children)
            {
                Walk(c);
            }

            var operands = new List<string>();
            var values = new List<string>();
            var inverses = new List<string>();
            bool hasZero = false;
            foreach (var c in g.Children)
            {
                var value = Units.Ohms(c.Resistance);
                operands.Add(NameOf(c));
                values.Add(value);
                inverses.Add("1/" + value);
                if (c.Resistance == 0)
                {
                    hasZero = true;
                }
            }

            if (g.Type == ConnectionType.Series)
            {
                lines.Add($"{names[g]} = {string.Join(" + ", operands)}   (послідовно)");
                lines.Add($"    R = {string.Join(" + ", values)} = {Units.Ohms(g.Resistance)}");
            }
            else
            {
                lines.Add($"{names[g]} = {string.Join(" || ", operands)}   (паралельно)");
                if (hasZero)
                {
                    lines.Add("    є гілка з опором 0 Ом → коротке замикання, R = 0 Ом");
                }
                else
                {
                    lines.Add($"    1/R = {string.Join(" + ", inverses)}");
                    lines.Add($"    R = {Units.Ohms(g.Resistance)}");
                }
            }
            lines.Add("");
        }

        if (Root is Element single)
        {
            lines.Add($"Коло складається з одного елемента {single.Name}:");
            lines.Add($"    R = {Units.Ohms(single.Ohms)}");
        }
        else
        {
            Walk(Root);
            lines.Add($"Загальний опір кола = {names[(Group)Root]} = {Units.Ohms(Root.Resistance)}");
        }
        return lines;
    }
}
