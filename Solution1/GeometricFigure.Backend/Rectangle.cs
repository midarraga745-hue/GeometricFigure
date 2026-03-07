namespace GeometricFigures.Backend;

public class Rectangle : Square
{
    private double _b;
    public double B
    {
        get => _b;
        set => _b = ValidateB(value);
    }

    public Rectangle(string name, double a, double b) : base(name, a)
    {
        B = b;
    }

    private static double ValidateB(double b)
    {
        if (b <= 0) throw new ArgumentException($"The side: {b}, is not valid.");
        return b;
    }

    public override double GetArea() => A * B;
    public override double GetPerimeter() => 2 * (A + B);
}
