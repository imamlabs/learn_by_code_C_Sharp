using System;

namespace Batch1.ForLoop
{
    internal static class Program
    {
        private static void Main()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine();
            for (int r = 1; r <= 3; r++)
            {
                for (int c = 1; c <= 3; c++)
                {
                    Console.Write($"{r * c} ");
                }
                Console.WriteLine();
            }
        }
    }
}
