using System;

class Program
{
    static void Main()
    {
        int[] numbers = { -4, 12, 7, -2, 15, 0, 9, -6 };

        int sum = 0;

        foreach (int number in numbers)
        {
            if (number > 0)
            {
                sum += number;
            }
        }

        Console.WriteLine($"Сумма положительных чисел: {sum}");
    }
}
