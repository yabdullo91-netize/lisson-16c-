using System;

namespace lisson_17;

public class Circle : Shape
{
    private int _radius;
    public Circle(int radius)
    {
        _radius = radius;
    }
    public override double CalculateArea()
    {
        return Math.PI* _radius *_radius;
    }
    public override string PrintDescription()
    {
        return base.PrintDescription();
    }
}
