using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.SwitchDemo  // mendeklarasikan namespace 'Batch1.SwitchDemo' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            int day = 3;  // mendeklarasikan dan menginisialisasi variabel 'day' dengan nilai 3
            switch (day)  // percabangan switch berdasarkan nilai [day]
            {  // awal blok kode
                case 1:  // label case untuk nilai yang cocok pada switch
                    Console.WriteLine("Mon");  // mencetak teks ke konsol diikuti newline
                    break;  // keluar dari blok switch/loop saat ini
                case 2:  // label case untuk nilai yang cocok pada switch
                    Console.WriteLine("Tue");  // mencetak teks ke konsol diikuti newline
                    break;  // keluar dari blok switch/loop saat ini
                case 3:  // label case untuk nilai yang cocok pada switch
                    Console.WriteLine("Wed");  // mencetak teks ke konsol diikuti newline
                    break;  // keluar dari blok switch/loop saat ini
                default:  // cabang default jika tidak ada case yang cocok
                    Console.WriteLine("Other");  // mencetak teks ke konsol diikuti newline
                    break;  // keluar dari blok switch/loop saat ini
            }  // akhir blok kode
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
