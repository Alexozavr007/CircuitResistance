namespace CircuitResistance.Model;

public abstract class CircuitNode
{
    public Group? Parent { get; internal set; }

    public abstract double Resistance { get; }
}
