using System.Globalization;

namespace CircuitResistance.Model;

public static class Units
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("uk-UA");

    public static readonly string[] UnitNames = { "Ом", "кОм", "МОм" };
    public static readonly double[] UnitFactors = { 1, 1e3, 1e6 };

    public static string Ohms(double r)
    {
        if (double.IsPositiveInfinity(r))
        {
            return "∞ Ом";
        }
        double a = Math.Abs(r);
        if (a >= 1e6)
        {
            return (r / 1e6).ToString("0.###", Uk) + " МОм";
        }
        if (a >= 1e3)
        {
            return (r / 1e3).ToString("0.###", Uk) + " кОм";
        }
        return r.ToString("0.###", Uk) + " Ом";
    }

    public static int BestUnit(double ohms)
    {
        if (ohms >= 1e6)
        {
            return 2;
        }
        if (ohms >= 1e3)
        {
            return 1;
        }
        return 0;
    }

    public static string KindName(ElementKind kind)
    {
        switch (kind)
        {
            case ElementKind.Resistor:
                return "Резистор";
            case ElementKind.Lamp:
                return "Лампа";
            case ElementKind.Rheostat:
                return "Реостат";
            case ElementKind.Heater:
                return "Нагрівальний елемент";
            default:
                return kind.ToString();
        }
    }

    public static string KindPrefix(ElementKind kind)
    {
        switch (kind)
        {
            case ElementKind.Resistor:
                return "R";
            case ElementKind.Lamp:
                return "HL";
            case ElementKind.Rheostat:
                return "RP";
            case ElementKind.Heater:
                return "EK";
            default:
                return "X";
        }
    }

    public static string ConnectionName(ConnectionType type)
    {
        if (type == ConnectionType.Series)
        {
            return "послідовно";
        }
        return "паралельно";
    }
}
