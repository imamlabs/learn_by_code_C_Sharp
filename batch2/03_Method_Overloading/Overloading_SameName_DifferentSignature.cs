// ============================================================
// File: Overloading_SameName_DifferentSignature.cs
// Tujuan: Menunjukkan bahwa beberapa method boleh memakai nama sama
//         selama *signature* berbeda (tipe/jumlah/urutan parameter).
// ============================================================

using System;

namespace Batch2.Overloading
{
    internal static class MathUtil
    {
        private static int Area(int w, int h) => w * h;                 // persegi panjang (int)

        private static double Area(double r) => Math.PI * r * r;        // lingkaran (double)

        private static double Area(double w, double h) => w * h;        // overload double

        private static void Main()
        {
            Console.WriteLine(Area(3, 4));      // panggil versi (int,int)
            Console.WriteLine(Area(2.5));       // panggil versi (double)
            Console.WriteLine(Area(3.2, 4.1));  // panggil versi (double,double)
        }
    }
}
