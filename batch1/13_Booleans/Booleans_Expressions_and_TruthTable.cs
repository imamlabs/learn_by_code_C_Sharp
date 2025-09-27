using System;

namespace Batch1.Booleans
{
    internal static class Program
    {
        private static void Main()
        {
            bool t = true;
            bool f = false;
            bool cmp = (5 > 3);
            Console.WriteLine($"{t} {f} {cmp}");
            Console.WriteLine($"true && true  = {true && true}");
            Console.WriteLine($"true && false = {true && false}");
            Console.WriteLine($"false&& true  = {false && true}");
            Console.WriteLine($"false&& false = {false && false}");
        }
    }
}
