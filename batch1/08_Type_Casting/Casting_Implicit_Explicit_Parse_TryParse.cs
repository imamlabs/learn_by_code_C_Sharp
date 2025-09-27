using System;

namespace Batch1.TypeCasting
{
    internal static class Program
    {
        private static void Main()
        {
            int i = 42;
            long L = i;
            double d = 9.99;
            int j = (int)d;
            string text = "123";
            int n = int.Parse(text);
            bool ok = int.TryParse("abc", out int value);
            Console.WriteLine($"Implicit: {L} | Explicit: {j} | Parse: {n} | TryParse ok={ok} value={value}");
        }
    }
}
