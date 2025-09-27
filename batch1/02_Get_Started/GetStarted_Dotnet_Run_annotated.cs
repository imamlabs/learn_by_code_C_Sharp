using System; // using mempersingkat pemanggilan Console  mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.GetStarted  // mendeklarasikan namespace 'Batch1.GetStarted' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static int Main()  // titik masuk program (method Main), return: int, parameter: tanpa parameter
        {  // awal blok kode
            // Menulis baris ke output; return 0 sebagai exit code sukses  baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
            Console.WriteLine("Getting started with C#.");  // mencetak teks ke konsol diikuti newline
            return 0;  // mengembalikan nilai/keluar dari method
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
