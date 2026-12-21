namespace CircuitResistance.Model;

public sealed class Group : CircuitNode
{
    private readonly List<CircuitNode> children = new List<CircuitNode>();

    public Group(ConnectionType type, IEnumerable<CircuitNode> items)
    {
        Type = type;
        foreach (var item in items)
        {
            Add(item);
        }
    }

    public ConnectionType Type { get; set; }

    public IReadOnlyList<CircuitNode> Children
    {
        get { return children; }
    }

    public int IndexOf(CircuitNode node)
    {
        return children.IndexOf(node);
    }

    public void Add(CircuitNode node)
    {
        Insert(children.Count, node);
    }

    public void Insert(int index, CircuitNode node)
    {
        node.Parent?.Remove(node);
        node.Parent = this;
        children.Insert(Math.Clamp(index, 0, children.Count), node);
    }

    public void Remove(CircuitNode node)
    {
        if (children.Remove(node))
        {
            node.Parent = null;
        }
    }

    internal void SetChildren(List<CircuitNode> items)
    {
        children.Clear();
        foreach (var item in items)
        {
            item.Parent = this;
            children.Add(item);
        }
    }

    public override double Resistance
    {
        get
        {
            var values = new List<double>();
            foreach (var child in children)
            {
                values.Add(child.Resistance);
            }

            if (Type == ConnectionType.Series)
            {
                return SeriesResistance(values);
            }
            return ParallelResistance(values);
        }
    }

    public static double SeriesResistance(IEnumerable<double> values)
    {
        double sum = 0;
        foreach (var r in values)
        {
            sum += r;
        }
        return sum;
    }

    public static double ParallelResistance(IEnumerable<double> values)
    {
        double inverseSum = 0;
        foreach (var r in values)
        {
            if (r == 0)
            {
                return 0; 
            }
            inverseSum += 1.0 / r;
        }
        return inverseSum == 0 ? double.PositiveInfinity : 1.0 / inverseSum;
    }
}
