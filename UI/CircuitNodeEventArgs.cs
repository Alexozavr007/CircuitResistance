using CircuitResistance.Model;

namespace CircuitResistance.UI;

public sealed class CircuitNodeEventArgs : EventArgs
{
    public CircuitNodeEventArgs(CircuitNode node)
    {
        Node = node;
    }

    public CircuitNode Node { get; }
}
