using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Project.Extensions
{
    internal static class ConsoleInput
    {
        public static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? s = Console.ReadLine()?.Trim();
                if (s.IsValidText()) return s!;
                Console.WriteLine("Invalid text!");
            }
        }

        public static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int n) && n >= min && n <= max) return n;
                Console.WriteLine($"Enter a number from {min} to {max}.");
            }
        }
    }
}