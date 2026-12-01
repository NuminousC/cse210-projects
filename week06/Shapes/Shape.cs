
public class Shape
{
    // Private member variable.
    private string _color;

    // Constructor.
    public Shape(string color)
    {
        _color = color;
    }

    // Returns the color of the shape.
    public string GetColor()
    {
        return _color;
    }

    // Changes the color of the shape.
    public void SetColor(string color)
    {
        _color = color;
    }

    // Virtual method that can be overridden by derived classes.
    public virtual double GetArea()
    {
        return 0;
    }
}
