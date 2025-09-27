// ============================================================
// File: Interface_Definition_Implementation.cs
// Tujuan: Memahami kontrak interface dan implementasinya oleh kelas.
// ============================================================

using System;

namespace Batch2.InterfaceDemo
{
    internal interface ILogger   // interface hanya berisi kontrak (method/properti/event); tanpa implementasi
    {
        void Log(string message);
    }

    internal class ConsoleLogger : ILogger // kelas mengimplementasikan kontrak
    {
        public void Log(string message)    // implementasi wajib sesuai tanda tangan interface
        {
            Console.WriteLine($"[LOG] {message}");
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            ILogger logger = new ConsoleLogger(); // variabel bertipe interface menunjuk implementasi nyata
            logger.Log("Hello Interface!");
        }
    }
}
