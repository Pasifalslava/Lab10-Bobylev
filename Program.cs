using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 4, 7, 12, 5, 18 };

        Console.WriteLine("Исходный массив (foreach):");
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine("\nИндексы и значения (for):");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"Индекс: {i}, значение: {numbers[i]}");
            numbers[i] = numbers[i] + 1;
        }

        Console.WriteLine("\nИзменённый массив (+1):");
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}
