using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.BreakContinue  // mendeklarasikan namespace 'Batch1.BreakContinue' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            for (int i = 0; i < 10; i++)  // perulangan for: inisialisasi [int i = 0], kondisi [i < 10], increment [i++]
            {  // awal blok kode
                if (i == 3)  // percabangan if dengan kondisi [i == 3]
                {  // awal blok kode
                    continue;  // lompat ke iterasi berikutnya pada loop
                }  // akhir blok kode
                if (i == 7)  // percabangan if dengan kondisi [i == 7]
                {  // awal blok kode
                    break;  // keluar dari blok switch/loop saat ini
                }  // akhir blok kode
                Console.Write($"{i} ");  // mencetak teks ke konsol tanpa newline
            }  // akhir blok kode
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
