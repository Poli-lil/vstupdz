using System;

//Task1
//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Выберите перевод температуры:");
//        Console.WriteLine("1 - Из Фаренгейта в Цельсий");
//        Console.WriteLine("2 - Из Цельсия в Фаренгейт");

//        int choice = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Введите температуру: ");
//        double temperature = Convert.ToDouble(Console.ReadLine());

//        if (choice == 1)
//        {
//            double celsius = (temperature - 32) * 5 / 9;
//            Console.WriteLine("Температура в Цельсиях: " + celsius);
//        }
//        else if (choice == 2)
//        {
//            double fahrenheit = temperature * 9 / 5 + 32;
//            Console.WriteLine("Температура в Фаренгейтах: " + fahrenheit);
//        }
//        else
//        {
//            Console.WriteLine("Неправильный выбор!");
//        }
//    }
//}

//Task2
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите первое число: ");
//        int a = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Введите второе число: ");
//        int b = Convert.ToInt32(Console.ReadLine());

//        if (a > b)
//        {
//            int temp = a;
//            a = b;
//            b = temp;
//        }

//        Console.WriteLine("Чётные числа в диапазоне:");

//        for (int i = a; i <= b; i++)
//        {
//            if (i % 2 == 0)
//            {
//                Console.Write(i + " ");
//            }
//        }
//    }
//}

//Task3
class Program
{
    static void Main()
    {
        Console.Write("Введите число: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int temp = number;
        int count = 0;
        int sum = 0;

        int n = number;

        while (n > 0)
        {
            count++;
            n /= 10;
        }
        n = number;
        while (n > 0)
        {
            int digit = n % 10;
            sum += (int)Math.Pow(digit, count);
            n /= 10;
        }

        if (sum == number)
        {
            Console.WriteLine("Это число Армстронга!");
        }
        else
        {
            Console.WriteLine("Это не число Армстронга!");
        }
    }
}