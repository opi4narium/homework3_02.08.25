using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите первое число: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введите второе число: ");
        int b = int.Parse(Console.ReadLine());

        int sum = a + b;
        int product = a * b;
        int difference = a - b;
        double average = (a + b) / 2.0;

        Console.WriteLine($"\nСумма чисел: {sum}");
        Console.WriteLine($"Произведение чисел: {product}");
        Console.WriteLine($"Разность чисел: {difference}");
        Console.WriteLine($"Среднее арифметическое: {average}");

        Console.Write("\nВведите четырёхзначное число: ");
        int number = int.Parse(Console.ReadLine());

        string numberStr = number.ToString();
        char[] digits = numberStr.ToCharArray();
        Array.Reverse(digits);
        string reversed = new string(digits);

        Console.WriteLine($"Обратный порядок цифр: {reversed}");

        if (number % 2 == 0)
        {
            Console.WriteLine("Число чётное");
        }
        else
        {
            Console.WriteLine("Число нечётное");
        }
    }
}