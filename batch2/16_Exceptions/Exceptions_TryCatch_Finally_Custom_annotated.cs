// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Exceptions_TryCatch_Finally_Custom.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Menangani error dengan try/catch, blok finally, dan custom exception.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Exceptions  // mendeklarasikan namespace 'Batch2.Exceptions'
{  // awal blok kode
    // Custom exception: turunkan dari Exception untuk jenis kesalahan spesifik domain.  baris kode C# — makna spesifik tergantung konteks blok
    internal class NegativeNumberException : Exception  // mendefinisikan class 'NegativeNumberException'
    {  // awal blok kode
        public NegativeNumberException(string paramName)  // baris kode C# — makna spesifik tergantung konteks blok
            : base($"Parameter '{paramName}' tidak boleh negatif.") { }  // baris kode C# — makna spesifik tergantung konteks blok
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static int SqrtInt(int x)  // method 'SqrtInt' mengembalikan 'int', parameter: int x
        {  // awal blok kode
            if (x < 0) throw new NegativeNumberException(nameof(x)); // validasi dan lempar exception khusus  baris kode C# — makna spesifik tergantung konteks blok
            // Untuk contoh, gunakan Math.Sqrt dan cast ke int.  baris kode C# — makna spesifik tergantung konteks blok
            return (int)Math.Sqrt(x);  // mengembalikan nilai/keluar dari method
        }  // akhir blok kode

        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            try  // baris kode C# — makna spesifik tergantung konteks blok
            {  // awal blok kode
                Console.WriteLine(SqrtInt(16));  // 4  mencetak teks ke konsol diikuti newline
                Console.WriteLine(SqrtInt(-1));  // memicu exception  mencetak teks ke konsol diikuti newline
            }  // akhir blok kode
            catch (NegativeNumberException ex)    // tangkap jenis spesifik terlebih dahulu  baris kode C# — makna spesifik tergantung konteks blok
            {  // awal blok kode
                Console.WriteLine($"Custom error: {ex.Message}");  // mencetak teks ke konsol diikuti newline
            }  // akhir blok kode
            catch (Exception ex)                  // fallback untuk jenis lain  baris kode C# — makna spesifik tergantung konteks blok
            {  // awal blok kode
                Console.WriteLine($"General error: {ex.Message}");  // mencetak teks ke konsol diikuti newline
            }  // akhir blok kode
            finally  // baris kode C# — makna spesifik tergantung konteks blok
            {  // awal blok kode
                Console.WriteLine("Finally selalu dieksekusi (cleanup, close file/DB, dsb).");  // mencetak teks ke konsol diikuti newline
            }  // akhir blok kode
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
