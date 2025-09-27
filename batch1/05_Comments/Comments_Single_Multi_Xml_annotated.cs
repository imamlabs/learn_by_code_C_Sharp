using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.Comments  // mendeklarasikan namespace 'Batch1.Comments' untuk mengelompokkan tipe
{  // awal blok kode
    /// <summary>Demo komentar</summary>  baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            Console.WriteLine("Single-line comment di atas baris ini.");  // mencetak teks ke konsol diikuti newline
            Console.WriteLine("Multi-line comment digunakan di atas.");  // mencetak teks ke konsol diikuti newline
            Console.WriteLine("XML doc biasanya di atas deklarasi.");  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
