using System;

namespace Batch1.BreakContinue
{
    internal static class Program
    {
        private static void Main()
        {
            for (int i = 0; i < 10; i++)
            {
                if (i == 3)
                {
                    continue;
                }
                if (i == 7)
                {
                    break;
                }
                Console.Write($"{i} ");
            }
        }
    }
}
