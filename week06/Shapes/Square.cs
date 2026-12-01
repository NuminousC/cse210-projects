using System;
public class Square : Shape
{
    // Private member variable.
    private double _side;

    // Constructor.
    public Square(string color, double side)
        : base(color)
    {
        _side = side;
    }

    // Overrides the GetArea method from Shape.
    public override double GetArea()
    {
        return _side * _side;
    }
}
