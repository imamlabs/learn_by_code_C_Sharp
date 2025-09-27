using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.Operators  // mendeklarasikan namespace 'Batch1.Operators' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            int a = 10, b = 3;  // mendeklarasikan dan menginisialisasi variabel 'a' dengan nilai 10, b = 3
            Console.WriteLine(a + b);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(a - b);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(a * b);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(a / b);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(a % b);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(a > b);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(a == b);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(a != b);  // mencetak teks ke konsol diikuti newline
            bool x = true, y = false;  // mendeklarasikan dan menginisialisasi variabel 'x' dengan nilai true, y = false
            Console.WriteLine(x && y);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(x || y);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(!x);  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
