namespace GeometricFigures.Backend;

public class Trapeze : Triangle
{
    private double _d;
    public double D
    {
        get => _d;
        set => _d = ValidateD(value);
    }

    public Trapeze(string name, double a, double b, double c, double d, double h) : base(name, a, b, c, h)
    {
        D = d;
    }

    private static double ValidateD(double d)
    {
        if (d <= 0) throw new ArgumentException($"The side: {d}, is not valid.");
        return d;
    }

    public override double GetArea() => (B + D) * H / 2;
    public override double GetPerimeter() => A + B + C + D;
}