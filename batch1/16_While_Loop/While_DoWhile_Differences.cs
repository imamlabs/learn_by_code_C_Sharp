using System;

namespace Batch1.WhileLoop
{
    internal static class Program
    {
        private static void Main()
        {
            int i = 0;
            while (i < 3)
            {
                Console.WriteLine($"while {i}");
                i++;
            }
            int j = 0;
            do
            {
                Console.WriteLine($"do {j}");
                j++;
            } while (j < 3);
        }
    }
}
