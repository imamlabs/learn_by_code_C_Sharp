using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.Output  // mendeklarasikan namespace 'Batch1.Output' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            Console.Write("A");  // mencetak teks ke konsol tanpa newline
            Console.Write("B");  // mencetak teks ke konsol tanpa newline
            Console.WriteLine();  // mencetak teks ke konsol diikuti newline
            Console.WriteLine("Hello");  // mencetak teks ke konsol diikuti newline
            string first = "C#";  // mendeklarasikan dan menginisialisasi variabel 'first' dengan nilai "C#"
            string second = "Output";  // mendeklarasikan dan menginisialisasi variabel 'second' dengan nilai "Output"
            Console.WriteLine(first + " " + second);  // mencetak teks ke konsol diikuti newline
            int year = 2025;  // mendeklarasikan dan menginisialisasi variabel 'year' dengan nilai 2025
            Console.WriteLine($"Year = {year}");  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
