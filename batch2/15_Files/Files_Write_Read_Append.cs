// ============================================================
// File: Files_Write_Read_Append.cs
// Tujuan: Operasi dasar file: tulis, baca seluruh, dan append menggunakan System.IO.
// ============================================================

using System;
using System.IO;    // namespace untuk I/O file

namespace Batch2.Files
{
    internal static class Program
    {
        private static void Main()
        {
            string path = "demo.txt";                    // nama file relatif

            File.WriteAllText(path, "Line A\nLine B");   // menulis teks (overwrite jika ada)

            string content = File.ReadAllText(path);     // membaca seluruh isi ke string
            Console.WriteLine(content.Replace("\n", "\\n")); // tampilkan dengan escape agar terlihat newline

            File.AppendAllText(path, "\nLine C");        // menambah baris di akhir file
            Console.WriteLine(File.ReadAllText(path));   // cek isi terbaru
        }
    }
}
