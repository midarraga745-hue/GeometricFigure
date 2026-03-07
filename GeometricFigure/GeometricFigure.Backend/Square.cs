namespace GeometricFigures.Backend;

public class Square : GeometricFigure
{
    private double _a;
    public double A
    {
        get => _a;
        set => _a = ValidateA(value);
    }

    public Square(string name, double a)
    {
        Name = name;
        A = a;
    }

    private static double ValidateA(double a)
    {
        if (a <= 0) throw new ArgumentException($"The side: {a}, is not valid.");
        return a;
    }

    public override double GetArea() => _a * _a;
    public override double GetPerimeter() => 4 * _a;
}
    
