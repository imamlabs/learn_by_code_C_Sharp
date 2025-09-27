using System;

namespace Batch1.Variables
{
    internal static class Program
    {
        private static void Main()
        {
            int count = 10;
            double price = 12.99;
            char initial = 'I';
            bool active = true;
            string name = "Imam";
            count = count + 5;
            const double Pi = 3.14159;
            var message = "Hello";
            Console.WriteLine($"{name} | {initial} | active={active} | price={price} | Pi={Pi} | count={count} | msg={message}");
        }
    }
}
