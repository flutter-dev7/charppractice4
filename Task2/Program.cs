

using Task2;

Rectangle rectangle = new Rectangle("Red", 5, 3);
Console.WriteLine($"Rectangle color: {rectangle.GetColor()}");
Console.WriteLine($"Rectangle area: {rectangle.GetArea()}");

Circle circle = new Circle("Blue", 5);
Console.WriteLine($"Circle color: {circle.GetColor()}");
Console.WriteLine($"Circle area: {circle.GetArea()}");