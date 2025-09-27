// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Interface_Definition_Implementation.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Memahami kontrak interface dan implementasinya oleh kelas.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.InterfaceDemo  // mendeklarasikan namespace 'Batch2.InterfaceDemo'
{  // awal blok kode
    internal interface ILogger   // interface hanya berisi kontrak (method/properti/event); tanpa implementasi  mendefinisikan interface 'ILogger'
    {  // awal blok kode
        void Log(string message);  // baris kode C# — makna spesifik tergantung konteks blok
    }  // akhir blok kode

    internal class ConsoleLogger : ILogger // kelas mengimplementasikan kontrak  mendefinisikan class 'ConsoleLogger'
    {  // awal blok kode
        public void Log(string message)    // implementasi wajib sesuai tanda tangan interface  baris kode C# — makna spesifik tergantung konteks blok
        {  // awal blok kode
            Console.WriteLine($"[LOG] {message}");  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            ILogger logger = new ConsoleLogger(); // variabel bertipe interface menunjuk implementasi nyata  baris kode C# — makna spesifik tergantung konteks blok
            logger.Log("Hello Interface!");  // baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
