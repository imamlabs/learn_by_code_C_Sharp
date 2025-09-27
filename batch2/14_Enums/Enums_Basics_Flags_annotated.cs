// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Enums_Basics_Flags.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Memahami enum sebagai kumpulan nama konstanta; contoh [Flags] untuk bitwise.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Enums  // mendeklarasikan namespace 'Batch2.Enums'
{  // awal blok kode
    // Enum dasar: nilai default dimulai 0,1,2,...  baris kode C# — makna spesifik tergantung konteks blok
    internal enum Status { Draft, Published, Archived }  // mendefinisikan enum 'Status'

    // Enum flags: gunakan power-of-two agar dapat digabung bitwise.  baris kode C# — makna spesifik tergantung konteks blok
    [Flags]  // baris kode C# — makna spesifik tergantung konteks blok
    internal enum Permissions  // mendefinisikan enum 'Permissions'
    {  // awal blok kode
        None = 0,  // baris kode C# — makna spesifik tergantung konteks blok
        Read = 1 << 0,   // 0001  baris kode C# — makna spesifik tergantung konteks blok
        Write = 1 << 1,  // 0010  baris kode C# — makna spesifik tergantung konteks blok
        Execute = 1 << 2,// 0100  baris kode C# — makna spesifik tergantung konteks blok
        All = Read | Write | Execute  // baris kode C# — makna spesifik tergantung konteks blok
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            Status s = Status.Published;  // baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(s); // "Published"  mencetak teks ke konsol diikuti newline

            Permissions p = Permissions.Read | Permissions.Write; // gabungan  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(p.HasFlag(Permissions.Read));       // true  mencetak teks ke konsol diikuti newline
            Console.WriteLine(p);                                 // "Read, Write"  mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
