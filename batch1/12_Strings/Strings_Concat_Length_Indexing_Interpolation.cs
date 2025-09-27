using System;

namespace Batch1.Strings
{
    internal static class Program
    {
        private static void Main()
        {
            string s = "W3Schools";
            Console.WriteLine(s.Length);
            char first = s[0];
            char last  = s[^1];
            Console.WriteLine($"{first} - {last}");
            Console.WriteLine(s.Substring(0, 2));
            string t = s + " C#";
            Console.WriteLine(t);
            int year = 2025;
            Console.WriteLine($"Learn {s} in {year}!");
        }
    }
}
