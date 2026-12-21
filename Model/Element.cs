namespace CircuitResistance.Model;

public class Element : CircuitNode {
    public string Name { get; set; }
    public ElementKind Kind { get; set; }
    public double Ohms { get; set; }

    public Element(string name, ElementKind kind, double ohms)
    {
        Name = name;
        Kind = kind;
        Ohms = ohms;
    }

    public override double Resistance
    {
        get { return Ohms; }
    }
}
