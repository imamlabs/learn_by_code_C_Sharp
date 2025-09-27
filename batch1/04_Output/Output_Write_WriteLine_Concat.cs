using System;

namespace Batch1.Output
{
    internal static class Program
    {
        private static void Main()
        {
            Console.Write("A");
            Console.Write("B");
            Console.WriteLine();
            Console.WriteLine("Hello");
            string first = "C#";
            string second = "Output";
            Console.WriteLine(first + " " + second);
            int year = 2025;
            Console.WriteLine($"Year = {year}");
        }
    }
}
