using System;
namespace Batch2.Methods
{
    internal static class MethodsBasics
    {
        private static int Add(int a, int b) { int result = a + b; return result; }
        private static void Say(string message) { Console.WriteLine(message); }
        private static void Main()
        {
            // Panggil Add dan cetak hasilnya
            int sum = Add(2,3);
            Console.WriteLine($"sum = {sum}");
            // Panggil Say: efek samping output
            Say("Hello from method!");
        }
    }
}
