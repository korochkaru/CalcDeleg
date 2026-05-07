using System;

public delegate int Znak(int a, int b);

public class Calculator
{
    public static int plus(int a, int b)
    {
        Console.WriteLine("Сложение");
        return a + b;
    }
    public static int minus(int a, int b)
    {
        Console.WriteLine("Вычитание");
        return a - b;
    }
    public static int umnoj(int a, int b)
    {
        Console.WriteLine("Умножение");
        return a * b;
    }
    public static int delenie(int a, int b)
    {
        Console.WriteLine("Деление");
        if (b == 0)
        {
            Console.WriteLine("Нельзя делить на ноль");
            return 0;
        }
        return a / b;
    }
    public static void Calculate(int num1, int num2, Znak operation)
    {
        int result = operation(num1, num2);
        Console.WriteLine($"Результат: {result}");
    }
    public static void Main(string[] args)
    {
        int number1, number2;

        Console.Write("Введите первое число: ");
        number1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите второе число: ");
        number2 = Convert.ToInt32(Console.ReadLine());

        string choice;
        {
            Console.Write("\nВыберите операцию\n1. Сложение\n2. Вычитание\n3. Умножение\n4. Деление\n0. Выход\n> ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Clear();
                    Calculate(number1, number2, plus);
                    break;
                case "2":
                    Console.Clear();
                    Calculate(number1, number2, minus);
                    break;
                case "3":
                    Console.Clear();
                    Calculate(number1, number2, umnoj);
                    break;
                case "4":
                    Console.Clear();
                    Calculate(number1, number2, delenie);
                    break;
                case "0":
                    Console.Clear();
                    Console.WriteLine("Прощайте.");
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Выберите действие из списка");
                    break;
            }
        } 
    }
}
