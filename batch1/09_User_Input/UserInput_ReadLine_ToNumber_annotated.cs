using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.UserInput  // mendeklarasikan namespace 'Batch1.UserInput' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            Console.Write("Masukkan usia: ");  // mencetak teks ke konsol tanpa newline
            string? line = Console.ReadLine();  // membaca satu baris input dari konsol (bisa null)
            if (string.IsNullOrWhiteSpace(line))  // percabangan if dengan kondisi [string.IsNullOrWhiteSpace(line)]
            {  // awal blok kode
                Console.WriteLine("Input kosong. Keluar.");  // mencetak teks ke konsol diikuti newline
                return;  // mengembalikan nilai/keluar dari method
            }  // akhir blok kode
            if (!int.TryParse(line, out int age))  // percabangan if dengan kondisi [!int.TryParse(line, out int age)]
            {  // awal blok kode
                Console.WriteLine("Input bukan angka valid.");  // mencetak teks ke konsol diikuti newline
                return;  // mengembalikan nilai/keluar dari method
            }  // akhir blok kode
            Console.WriteLine($"Usia anda: {age} tahun.");  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
