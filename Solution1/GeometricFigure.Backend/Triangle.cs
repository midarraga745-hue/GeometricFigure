namespace GeometricFigures.Backend;

public class Triangle : Rectangle
{
    private double _c;
    private double _h;
    public double C
    {
        get => _c;
        set => _c = ValidateC(value);
    }
    public double H
    {
        get => _h;
        set => _h = ValidateH(value);
    }

    public Triangle(string name, double a, double b, double c, double h) : base(name, a, b)
    {
        C = c;
        H = h;
    }

    private static double ValidateC(double c)
    {
        if (c <= 0) throw new ArgumentException($"The side: {c}, is not valid.");
        return c;
    }

    private static double ValidateH(double h)
    {
        if (h <= 0) throw new ArgumentException($"The height: {h}, is not valid.");
        return h;
    }

    public override double GetArea() => (B * H) / 2;
    public override double GetPerimeter() => A + B + C;
}