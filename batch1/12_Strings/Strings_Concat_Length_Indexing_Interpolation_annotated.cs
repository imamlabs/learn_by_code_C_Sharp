using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.Strings  // mendeklarasikan namespace 'Batch1.Strings' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            string s = "W3Schools";  // mendeklarasikan dan menginisialisasi variabel 's' dengan nilai "W3Schools"
            Console.WriteLine(s.Length);  // mencetak teks ke konsol diikuti newline
            char first = s[0];  // mendeklarasikan dan menginisialisasi variabel 'first' dengan nilai s[0]
            char last  = s[^1];  // mendeklarasikan dan menginisialisasi variabel 'last' dengan nilai s[^1]
            Console.WriteLine($"{first} - {last}");  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(s.Substring(0, 2));  // mencetak teks ke konsol diikuti newline
            string t = s + " C#";  // mendeklarasikan dan menginisialisasi variabel 't' dengan nilai s + " C#"
            Console.WriteLine(t);  // mencetak teks ke konsol diikuti newline
            int year = 2025;  // mendeklarasikan dan menginisialisasi variabel 'year' dengan nilai 2025
            Console.WriteLine($"Learn {s} in {year}!");  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
