using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.IfElse  // mendeklarasikan namespace 'Batch1.IfElse' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            int score = 78;  // mendeklarasikan dan menginisialisasi variabel 'score' dengan nilai 78
            if (score >= 90)  // percabangan if dengan kondisi [score >= 90]
            {  // awal blok kode
                Console.WriteLine("Grade A");  // mencetak teks ke konsol diikuti newline
            }  // akhir blok kode
            else if (score >= 80)  // percabangan else-if dengan kondisi [score >= 80]
            {  // awal blok kode
                Console.WriteLine("Grade B");  // mencetak teks ke konsol diikuti newline
            }  // akhir blok kode
            else if (score >= 70)  // percabangan else-if dengan kondisi [score >= 70]
            {  // awal blok kode
                Console.WriteLine("Grade C");  // mencetak teks ke konsol diikuti newline
            }  // akhir blok kode
            else  // cabang else saat kondisi sebelumnya false
            {  // awal blok kode
                Console.WriteLine("Grade D");  // mencetak teks ke konsol diikuti newline
            }  // akhir blok kode
            string pass = (score >= 70) ? "Lulus" : "Tidak Lulus";  // mendeklarasikan dan menginisialisasi variabel 'pass' dengan nilai (score >= 70) ? "Lulus" : "Tidak Lulus"
            Console.WriteLine(pass);  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
