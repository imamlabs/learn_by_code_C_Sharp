using System;

namespace Batch1.IfElse
{
    internal static class Program
    {
        private static void Main()
        {
            int score = 78;
            if (score >= 90)
            {
                Console.WriteLine("Grade A");
            }
            else if (score >= 80)
            {
                Console.WriteLine("Grade B");
            }
            else if (score >= 70)
            {
                Console.WriteLine("Grade C");
            }
            else
            {
                Console.WriteLine("Grade D");
            }
            string pass = (score >= 70) ? "Lulus" : "Tidak Lulus";
            Console.WriteLine(pass);
        }
    }
}
