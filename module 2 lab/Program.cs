using System;

public class OrderService
{
    private double CalculateTotal(int quantity, double price)
    {
        return quantity * price;
    }

    public void CreateOrder(string productName, int quantity, double price)
    {
        Console.WriteLine($"Order for {productName} created. Total: {CalculateTotal(quantity, price)}");
    }

    public void UpdateOrder(string productName, int quantity, double price)
    {
        Console.WriteLine($"Order for {productName} updated. New total: {CalculateTotal(quantity, price)}");
    }
}

public abstract class Vehicle
{
    public abstract string Name { get; }
    public void Start() { Console.WriteLine($"{Name} is starting"); }
    public void Stop() { Console.WriteLine($"{Name} is stopping"); }
}

public class Car : Vehicle { public override string Name => "Car"; }
public class Truck : Vehicle { public override string Name => "Truck"; }

public class Calculator
{
    public int Add(int a, int b) { return a + b; }
}

public class Worker
{
    public void DoSomething() { Console.WriteLine("Doing something..."); }
}

public class Circle
{
    private double radius;
    public Circle(double r) { radius = r; }
    public double CalculateArea() { return Math.PI * radius * radius; }
}

public class Square
{
    private double side;
    public Square(double s) { side = s; }
    public double CalculateArea() { return side * side; }
}

public class MathOperations
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}

class Program
{
    static void Main()
    {
        // DRY
        var orderService = new OrderService();
        orderService.CreateOrder("Laptop", 2, 1000);
        orderService.UpdateOrder("Laptop", 3, 950);

        Vehicle car = new Car();
        car.Start(); car.Stop();
        Vehicle truck = new Truck();
        truck.Start(); truck.Stop();

        // KISS
        var calc = new Calculator();
        Console.WriteLine("2 + 3 = " + calc.Add(2, 3));

        var worker = new Worker();
        worker.DoSomething();

        // YAGNI
        var circle = new Circle(5);
        Console.WriteLine("Circle area = " + circle.CalculateArea());

        var square = new Square(4);
        Console.WriteLine("Square area = " + square.CalculateArea());

        var math = new MathOperations();
        Console.WriteLine("7 + 8 = " + math.Add(7, 8));
    }
}
