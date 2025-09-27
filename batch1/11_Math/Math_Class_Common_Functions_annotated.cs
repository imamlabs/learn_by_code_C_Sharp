using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.MathDemo  // mendeklarasikan namespace 'Batch1.MathDemo' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            Console.WriteLine(System.Math.Abs(-10));  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(System.Math.Max(3, 7));  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(System.Math.Min(3, 7));  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(System.Math.Pow(2, 8));  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(System.Math.Sqrt(16));  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(System.Math.Round(3.6));  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(System.Math.Ceiling(3.1));  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(System.Math.Floor(3.9));  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
