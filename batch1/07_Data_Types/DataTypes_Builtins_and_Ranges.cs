using System;

namespace Batch1.DataTypes
{
    internal static class Program
    {
        private static void Main()
        {
            sbyte a = -5;
            byte b = 250;
            int c = 2_000_000_000;
            long d = 9_000_000_000;
            float f = 3.14f;
            double g = 3.1415926535;
            decimal h = 3.1415926535m;
            char ch = 'C';
            string s = "C#";
            bool ok = true;
            Console.WriteLine($"{a},{b},{c},{d} | {f},{g},{h} | {ch},{s} | ok={ok}");
        }
    }
}
