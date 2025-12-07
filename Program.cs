using System;

namespace MyApp.Models
{
    class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}

class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }

    public Car(string brand, string model, int year, int mileage)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Mileage = mileage;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Автомобиль: {Brand} {Model}");
        Console.WriteLine($"Год выпуска: {Year}");
        Console.WriteLine($"Пробег: {Mileage} км");
        Console.WriteLine();
    }
}

struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

struct Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }
    public Point Position { get; set; }

    public Rectangle(int width, int height, Point position)
    {
        Width = width;
        Height = height;
        Position = position;
    }

    public int CalculateArea()
    {
        return Width * Height;
    }

    public int CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }

    public bool ContainsPoint(Point point)
    {
        return point.X >= Position.X &&
               point.X <= Position.X + Width &&
               point.Y >= Position.Y &&
               point.Y <= Position.Y + Height;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Прямоугольник: позиция ({Position.X},{Position.Y}), ширина {Width}, высота {Height}");
        Console.WriteLine($"Площадь: {CalculateArea()}");
        Console.WriteLine($"Периметр: {CalculatePerimeter()}");
    }
}

class ValueChecker
{
    public void CheckType(object input)
    {
        Console.WriteLine($"Проверка значения: {input}");
        Console.WriteLine($"Тип: {input.GetType()}");

        if (input.GetType().IsValueType)
        {
            Console.WriteLine("Это значимый тип (value type)");
        }
        else
        {
            Console.WriteLine("Это ссылочный тип (reference type)");
        }

        if (input is int)
        {
            Console.WriteLine("Это целое число (int)");
        }
        else if (input is string)
        {
            Console.WriteLine("Это строка (string)");
        }
        else if (input is bool)
        {
            Console.WriteLine("Это булево значение (bool)");
        }
        else if (input is double)
        {
            Console.WriteLine("Это число с плавающей точкой (double)");
        }

        Console.WriteLine();
    }
}

namespace MyApp
{
    class System
    {
        public string Name { get; set; }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ЗАДАНИЕ 1: Класс «Автомобиль» ===");
        Car car1 = new Car("Toyota", "Camry", 2020, 50000);
        Car car2 = new Car("BMW", "X5", 2022, 15000);

        car1.PrintInfo();
        car2.PrintInfo();

        Console.WriteLine("=== ЗАДАНИЕ 2: Работа с пространствами имён ===");
        MyApp.Models.User user = new MyApp.Models.User
        {
            Name = "Иван Иванов",
            Email = "ivan@example.com",
            IsActive = true
        };

        Console.WriteLine($"Пользователь: {user.Name}");
        Console.WriteLine($"Email: {user.Email}");
        Console.WriteLine($"Активен: {(user.IsActive ? "Да" : "Нет")}");
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 3: Проверка типа значений ===");
        ValueChecker checker = new ValueChecker();
        checker.CheckType(42);
        checker.CheckType("Привет, мир!");
        checker.CheckType(true);
        checker.CheckType(3.14);

        Console.WriteLine("=== ЗАДАНИЕ 4: Использование глобального пространства имён ===");
        MyApp.System mySystem = new MyApp.System();
        mySystem.Name = "Моя система";

        Console.WriteLine($"Мой класс System: {mySystem.Name}");

        global::System.Console.WriteLine("Это вывод из глобального пространства System");
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 5: Класс «Прямоугольник» ===");
        Rectangle rect = new Rectangle(20, 15, new Point(10, 10));
        rect.PrintInfo();

        Console.WriteLine();

        Point point1 = new Point(15, 15);
        Point point2 = new Point(5, 5);
        Point point3 = new Point(25, 20);
        Point point4 = new Point(30, 30);

        Console.WriteLine($"Точка ({point1.X},{point1.Y}) внутри прямоугольника: {rect.ContainsPoint(point1)}");
        Console.WriteLine($"Точка ({point2.X},{point2.Y}) внутри прямоугольника: {rect.ContainsPoint(point2)}");
        Console.WriteLine($"Точка ({point3.X},{point3.Y}) внутри прямоугольника: {rect.ContainsPoint(point3)}");
        Console.WriteLine($"Точка ({point4.X},{point4.Y}) внутри прямоугольника: {rect.ContainsPoint(point4)}");
    }
}