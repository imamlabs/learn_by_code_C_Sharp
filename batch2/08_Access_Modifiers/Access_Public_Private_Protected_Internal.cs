// ============================================================
// File: Access_Public_Private_Protected_Internal.cs
// Tujuan: Memahami pengaruh modifier akses terhadap visibilitas anggota.
// ============================================================

using System;

namespace Batch2.Access
{
    public class Base
    {
        public int Pub = 1;         // dapat diakses dari mana saja
        private int Pri = 2;        // hanya di dalam kelas ini
        protected int Pro = 3;      // di kelas ini & turunan
        internal int Int = 4;       // di assembly yang sama
        protected internal int PI = 5;// di turunan ATAU assembly yang sama
        private protected int PP = 6;// di turunan dan assembly yang sama

        public int ReadPrivate() => Pri; // expose bacaan aman untuk demonstrasi
    }

    public class Derived : Base
    {
        public int SumVisibleToDerived()
        {
            // Pri tidak bisa diakses di sini karena private di Base
            return Pub + Pro + Int + PI + PP;
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            var b = new Base();
            Console.WriteLine(b.Pub);        // ok
            Console.WriteLine(b.Int);        // ok (assembly sama)
            Console.WriteLine(b.PI);         // ok (protected internal)
            // Console.WriteLine(b.Pro);     // error: protected (butuh turunan)
            // Console.WriteLine(b.PP);      // error: private protected (butuh turunan + assembly sama)
            Console.WriteLine(b.ReadPrivate()); // akses nilai private via method publik
        }
    }
}
