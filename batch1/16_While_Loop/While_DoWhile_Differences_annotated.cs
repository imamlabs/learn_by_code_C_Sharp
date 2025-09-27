using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.WhileLoop  // mendeklarasikan namespace 'Batch1.WhileLoop' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            int i = 0;  // mendeklarasikan dan menginisialisasi variabel 'i' dengan nilai 0
            while (i < 3)  // perulangan while selama kondisi [i < 3] bernilai true
            {  // awal blok kode
                Console.WriteLine($"while {i}");  // mencetak teks ke konsol diikuti newline
                i++;  // baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
            }  // akhir blok kode
            int j = 0;  // mendeklarasikan dan menginisialisasi variabel 'j' dengan nilai 0
            do  // awal dari do..while: body dieksekusi minimal sekali
            {  // awal blok kode
                Console.WriteLine($"do {j}");  // mencetak teks ke konsol diikuti newline
                j++;  // baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
            } while (j < 3);  // baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
