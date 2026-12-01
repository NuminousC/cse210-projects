
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a list that can hold Shape objects.
        List<Shape> shapes = new List<Shape>();

        // Create different shapes and add them to the list.
        Square square = new Square("Red", 5);
        Rectangle rectangle = new Rectangle("Blue", 4, 6);
        Circle circle = new Circle("Green", 3);

        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);

        // Display the color and area of each shape.
        foreach (Shape shape in shapes)
        {
            Console.WriteLine();
            Console.WriteLine("Shape Information");
            Console.WriteLine("-----------------");

            Console.WriteLine("Color: " + shape.GetColor());

            Console.WriteLine(
                "Area: " + shape.GetArea().ToString("F2"));
        }
    }
}
