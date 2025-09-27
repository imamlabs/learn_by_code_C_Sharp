using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.Booleans  // mendeklarasikan namespace 'Batch1.Booleans' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            bool t = true;  // mendeklarasikan dan menginisialisasi variabel 't' dengan nilai true
            bool f = false;  // mendeklarasikan dan menginisialisasi variabel 'f' dengan nilai false
            bool cmp = (5 > 3);  // mendeklarasikan dan menginisialisasi variabel 'cmp' dengan nilai (5 > 3)
            Console.WriteLine($"{t} {f} {cmp}");  // mencetak teks ke konsol diikuti newline
            Console.WriteLine($"true && true  = {true && true}");  // mencetak teks ke konsol diikuti newline
            Console.WriteLine($"true && false = {true && false}");  // mencetak teks ke konsol diikuti newline
            Console.WriteLine($"false&& true  = {false && true}");  // mencetak teks ke konsol diikuti newline
            Console.WriteLine($"false&& false = {false && false}");  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
