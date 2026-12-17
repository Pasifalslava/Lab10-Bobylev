using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 3, 8, 12, 5, 7, 10, 15, 4 };

        int count = 0;

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                count++;
            }
        }

        Console.WriteLine($"Количество чётных чисел: {count}");
    }
}
