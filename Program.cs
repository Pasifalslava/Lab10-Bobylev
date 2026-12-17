using System;

class Program
{
    static void Main()
    {
        string[] subjects =
        {
            "Математика",
            "Информатика",
            "Физика",
            "История",
            "Английский язык"
        };

        foreach (string subject in subjects)
        {
            Console.WriteLine($"Я изучаю предмет: {subject}");
        }
    }
}
