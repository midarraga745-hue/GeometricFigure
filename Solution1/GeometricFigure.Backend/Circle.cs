namespace GeometricFigures.Backend;

public class Circle : GeometricFigure
{
    private double _r;
    public double R
    {
        get => _r;
        set => _r = ValidateR(value);
    }

    public Circle(string name, double r)
    {
        Name = name;
        R = r;
    }

    private static double ValidateR(double r)
    {
        if (r <= 0) throw new ArgumentException($"The radius: {r}, is not valid.");
        return r;
    }

    public override double GetArea() => Math.PI * _r * _r;
    public override double GetPerimeter() => 2 * Math.PI * _r;
}

