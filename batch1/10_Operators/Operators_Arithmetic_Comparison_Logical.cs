using System;

namespace Batch1.Operators
{
    internal static class Program
    {
        private static void Main()
        {
            int a = 10, b = 3;
            Console.WriteLine(a + b);
            Console.WriteLine(a - b);
            Console.WriteLine(a * b);
            Console.WriteLine(a / b);
            Console.WriteLine(a % b);
            Console.WriteLine(a > b);
            Console.WriteLine(a == b);
            Console.WriteLine(a != b);
            bool x = true, y = false;
            Console.WriteLine(x && y);
            Console.WriteLine(x || y);
            Console.WriteLine(!x);
        }
    }
}
