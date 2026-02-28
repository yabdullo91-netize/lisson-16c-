using System;

namespace lisson_17;

public abstract class Shape
{
    private  string _description;
    public abstract double CalculateArea();
    public virtual string PrintDescription()
    {
        return _description;
    }

}
