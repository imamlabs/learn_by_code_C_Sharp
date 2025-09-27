// ============================================================
// File: Constructors_Default_Param_Overload_Chaining.cs
// Tujuan: Menjelaskan konstruktor default, overload, dan chaining (: this(...)).
// ============================================================

using System;

namespace Batch2.Ctors
{
    internal class Box
    {
        public int W { get; }      // lebar (read-only auto-property)
        public int H { get; }      // tinggi

        // Konstruktor default: set nilai bawaan.
        public Box() : this(1, 1)  // chaining: panggil konstruktor lain agar logika inisialisasi terpusat
        {
        }

        // Konstruktor dengan parameter: set nilai sesuai argumen.
        public Box(int w, int h)
        {
            W = w;                 // tetapkan ke auto-property read-only (init pada ctor)
            H = h;
        }

        public int Area() => W * H;
    }

    internal static class Program
    {
        private static void Main()
        {
            var a = new Box();        // pakai default -> (1,1)
            var b = new Box(3, 4);    // pakai parameter -> (3,4)
            Console.WriteLine(a.Area());
            Console.WriteLine(b.Area());
        }
    }
}
