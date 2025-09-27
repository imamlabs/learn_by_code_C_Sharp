// ============================================================
// File: Exceptions_TryCatch_Finally_Custom.cs
// Tujuan: Menangani error dengan try/catch, blok finally, dan custom exception.
// ============================================================

using System;

namespace Batch2.Exceptions
{
    // Custom exception: turunkan dari Exception untuk jenis kesalahan spesifik domain.
    internal class NegativeNumberException : Exception
    {
        public NegativeNumberException(string paramName)
            : base($"Parameter '{paramName}' tidak boleh negatif.") { }
    }

    internal static class Program
    {
        private static int SqrtInt(int x)
        {
            if (x < 0) throw new NegativeNumberException(nameof(x)); // validasi dan lempar exception khusus
            // Untuk contoh, gunakan Math.Sqrt dan cast ke int.
            return (int)Math.Sqrt(x);
        }

        private static void Main()
        {
            try
            {
                Console.WriteLine(SqrtInt(16));  // 4
                Console.WriteLine(SqrtInt(-1));  // memicu exception
            }
            catch (NegativeNumberException ex)    // tangkap jenis spesifik terlebih dahulu
            {
                Console.WriteLine($"Custom error: {ex.Message}");
            }
            catch (Exception ex)                  // fallback untuk jenis lain
            {
                Console.WriteLine($"General error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Finally selalu dieksekusi (cleanup, close file/DB, dsb).");
            }
        }
    }
}
