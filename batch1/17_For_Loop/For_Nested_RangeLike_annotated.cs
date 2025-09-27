using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.ForLoop  // mendeklarasikan namespace 'Batch1.ForLoop' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            for (int i = 0; i < 5; i++)  // perulangan for: inisialisasi [int i = 0], kondisi [i < 5], increment [i++]
            {  // awal blok kode
                Console.Write($"{i} ");  // mencetak teks ke konsol tanpa newline
            }  // akhir blok kode
            Console.WriteLine();  // mencetak teks ke konsol diikuti newline
            for (int r = 1; r <= 3; r++)  // perulangan for: inisialisasi [int r = 1], kondisi [r <= 3], increment [r++]
            {  // awal blok kode
                for (int c = 1; c <= 3; c++)  // perulangan for: inisialisasi [int c = 1], kondisi [c <= 3], increment [c++]
                {  // awal blok kode
                    Console.Write($"{r * c} ");  // mencetak teks ke konsol tanpa newline
                }  // akhir blok kode
                Console.WriteLine();  // mencetak teks ke konsol diikuti newline
            }  // akhir blok kode
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
