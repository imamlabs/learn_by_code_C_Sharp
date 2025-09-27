// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Access_Public_Private_Protected_Internal.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Memahami pengaruh modifier akses terhadap visibilitas anggota.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Access  // mendeklarasikan namespace 'Batch2.Access'
{  // awal blok kode
    public class Base  // mendefinisikan class 'Base'
    {  // awal blok kode
        public int Pub = 1;         // dapat diakses dari mana saja  baris kode C# — makna spesifik tergantung konteks blok
        private int Pri = 2;        // hanya di dalam kelas ini  baris kode C# — makna spesifik tergantung konteks blok
        protected int Pro = 3;      // di kelas ini & turunan  baris kode C# — makna spesifik tergantung konteks blok
        internal int Int = 4;       // di assembly yang sama  baris kode C# — makna spesifik tergantung konteks blok
        protected internal int PI = 5;// di turunan ATAU assembly yang sama  baris kode C# — makna spesifik tergantung konteks blok
        private protected int PP = 6;// di turunan dan assembly yang sama  baris kode C# — makna spesifik tergantung konteks blok

        public int ReadPrivate() => Pri; // expose bacaan aman untuk demonstrasi  baris kode C# — makna spesifik tergantung konteks blok
    }  // akhir blok kode

    public class Derived : Base  // mendefinisikan class 'Derived'
    {  // awal blok kode
        public int SumVisibleToDerived()  // method 'SumVisibleToDerived' mengembalikan 'int', parameter: tanpa parameter
        {  // awal blok kode
            // Pri tidak bisa diakses di sini karena private di Base  baris kode C# — makna spesifik tergantung konteks blok
            return Pub + Pro + Int + PI + PP;  // mengembalikan nilai/keluar dari method
        }  // akhir blok kode
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            var b = new Base();  // deklarasi + inisialisasi variabel 'b' dengan nilai new Base()
            Console.WriteLine(b.Pub);        // ok  mencetak teks ke konsol diikuti newline
            Console.WriteLine(b.Int);        // ok (assembly sama)  mencetak teks ke konsol diikuti newline
            Console.WriteLine(b.PI);         // ok (protected internal)  mencetak teks ke konsol diikuti newline
            // Console.WriteLine(b.Pro);     // error: protected (butuh turunan)  mencetak teks ke konsol diikuti newline
            // Console.WriteLine(b.PP);      // error: private protected (butuh turunan + assembly sama)  mencetak teks ke konsol diikuti newline
            Console.WriteLine(b.ReadPrivate()); // akses nilai private via method publik  mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
