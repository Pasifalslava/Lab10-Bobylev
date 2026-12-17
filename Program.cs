using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 12, 18, 7, 25, 10, 4, 15 };

        int sum = 0;

        foreach (int number in numbers)
        {
            if (number >= 10)
            {
                sum += number;
            }
        }

        Console.WriteLine($"Сумма чисел >= 10: {sum}");
    }
}
