using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.Syntax  // mendeklarasikan namespace 'Batch1.Syntax' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            int a = 5;  // mendeklarasikan dan menginisialisasi variabel 'a' dengan nilai 5
            int b = 3;  // mendeklarasikan dan menginisialisasi variabel 'b' dengan nilai 3
            int sum = a + b;  // mendeklarasikan dan menginisialisasi variabel 'sum' dengan nilai a + b
            Console.WriteLine(sum);  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
