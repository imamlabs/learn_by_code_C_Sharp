using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.DataTypes  // mendeklarasikan namespace 'Batch1.DataTypes' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            sbyte a = -5;  // mendeklarasikan dan menginisialisasi variabel 'a' dengan nilai -5
            byte b = 250;  // mendeklarasikan dan menginisialisasi variabel 'b' dengan nilai 250
            int c = 2_000_000_000;  // mendeklarasikan dan menginisialisasi variabel 'c' dengan nilai 2_000_000_000
            long d = 9_000_000_000;  // mendeklarasikan dan menginisialisasi variabel 'd' dengan nilai 9_000_000_000
            float f = 3.14f;  // mendeklarasikan dan menginisialisasi variabel 'f' dengan nilai 3.14f
            double g = 3.1415926535;  // mendeklarasikan dan menginisialisasi variabel 'g' dengan nilai 3.1415926535
            decimal h = 3.1415926535m;  // mendeklarasikan dan menginisialisasi variabel 'h' dengan nilai 3.1415926535m
            char ch = 'C';  // mendeklarasikan dan menginisialisasi variabel 'ch' dengan nilai 'C'
            string s = "C#";  // mendeklarasikan dan menginisialisasi variabel 's' dengan nilai "C#"
            bool ok = true;  // mendeklarasikan dan menginisialisasi variabel 'ok' dengan nilai true
            Console.WriteLine($"{a},{b},{c},{d} | {f},{g},{h} | {ch},{s} | ok={ok}");  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
