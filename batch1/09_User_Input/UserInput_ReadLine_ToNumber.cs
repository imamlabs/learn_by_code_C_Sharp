using System;

namespace Batch1.UserInput
{
    internal static class Program
    {
        private static void Main()
        {
            Console.Write("Masukkan usia: ");
            string? line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
            {
                Console.WriteLine("Input kosong. Keluar.");
                return;
            }
            if (!int.TryParse(line, out int age))
            {
                Console.WriteLine("Input bukan angka valid.");
                return;
            }
            Console.WriteLine($"Usia anda: {age} tahun.");
        }
    }
}
