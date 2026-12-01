using System;

namespace Shapes;

public class Program
{
    public static void Main()
    {
        List<Shape> shapes = new List<Shape>
        {
            new Square("Blue", 5),
            new Rectangle("Red", 4, 6),
            new Circle("Green", 3),
            new Square("Yellow", 2.5),
            new Rectangle("Purple", 2.5, 8)
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine(
                $"Color: {shape.GetColor()} | Area: {shape.GetArea():F2}");
        }
    }
}