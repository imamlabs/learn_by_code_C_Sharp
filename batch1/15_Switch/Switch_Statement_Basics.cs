using System;

namespace Batch1.SwitchDemo
{
    internal static class Program
    {
        private static void Main()
        {
            int day = 3;
            switch (day)
            {
                case 1:
                    Console.WriteLine("Mon");
                    break;
                case 2:
                    Console.WriteLine("Tue");
                    break;
                case 3:
                    Console.WriteLine("Wed");
                    break;
                default:
                    Console.WriteLine("Other");
                    break;
            }
        }
    }
}
