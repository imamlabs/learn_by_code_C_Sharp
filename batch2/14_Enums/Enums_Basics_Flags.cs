// ============================================================
// File: Enums_Basics_Flags.cs
// Tujuan: Memahami enum sebagai kumpulan nama konstanta; contoh [Flags] untuk bitwise.
// ============================================================

using System;

namespace Batch2.Enums
{
    // Enum dasar: nilai default dimulai 0,1,2,...
    internal enum Status { Draft, Published, Archived }

    // Enum flags: gunakan power-of-two agar dapat digabung bitwise.
    [Flags]
    internal enum Permissions
    {
        None = 0,
        Read = 1 << 0,   // 0001
        Write = 1 << 1,  // 0010
        Execute = 1 << 2,// 0100
        All = Read | Write | Execute
    }

    internal static class Program
    {
        private static void Main()
        {
            Status s = Status.Published;
            Console.WriteLine(s); // "Published"

            Permissions p = Permissions.Read | Permissions.Write; // gabungan
            Console.WriteLine(p.HasFlag(Permissions.Read));       // true
            Console.WriteLine(p);                                 // "Read, Write"
        }
    }
}
