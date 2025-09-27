using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.TypeCasting  // mendeklarasikan namespace 'Batch1.TypeCasting' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            int i = 42;  // mendeklarasikan dan menginisialisasi variabel 'i' dengan nilai 42
            long L = i;  // mendeklarasikan dan menginisialisasi variabel 'L' dengan nilai i
            double d = 9.99;  // mendeklarasikan dan menginisialisasi variabel 'd' dengan nilai 9.99
            int j = (int)d;  // mendeklarasikan dan menginisialisasi variabel 'j' dengan nilai (int)d
            string text = "123";  // mendeklarasikan dan menginisialisasi variabel 'text' dengan nilai "123"
            int n = int.Parse(text);  // mendeklarasikan dan menginisialisasi variabel 'n' dengan nilai int.Parse(text)
            bool ok = int.TryParse("abc", out int value);  // mendeklarasikan dan menginisialisasi variabel 'ok' dengan nilai int.TryParse("abc", out int value)
            Console.WriteLine($"Implicit: {L} | Explicit: {j} | Parse: {n} | TryParse ok={ok} value={value}");  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
