// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Files_Write_Read_Append.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Operasi dasar file: tulis, baca seluruh, dan append menggunakan System.IO.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'
using System.IO;    // namespace untuk I/O file  mengimpor namespace 'System.IO'

namespace Batch2.Files  // mendeklarasikan namespace 'Batch2.Files'
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            string path = "demo.txt";                    // nama file relatif  baris kode C# — makna spesifik tergantung konteks blok

            File.WriteAllText(path, "Line A\nLine B");   // menulis teks (overwrite jika ada)  baris kode C# — makna spesifik tergantung konteks blok

            string content = File.ReadAllText(path);     // membaca seluruh isi ke string  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(content.Replace("\n", "\\n")); // tampilkan dengan escape agar terlihat newline  mencetak teks ke konsol diikuti newline

            File.AppendAllText(path, "\nLine C");        // menambah baris di akhir file  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(File.ReadAllText(path));   // cek isi terbaru  mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
