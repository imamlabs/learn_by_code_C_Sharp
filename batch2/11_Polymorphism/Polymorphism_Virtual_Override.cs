// ============================================================
// File: Polymorphism_Virtual_Override.cs
// Tujuan: Menunjukkan dispatch dinamis via 'virtual' dan 'override'.
// ============================================================

using System;

namespace Batch2.Polymorphism
{
    internal class Shape
    {
        // Tandai 'virtual' agar dapat di override di kelas turunan.
        public virtual double Area() => 0;
    }

    internal class Rect : Shape
    {
        public double W { get; }
        public double H { get; }
        public Rect(double w, double h) { W = w; H = h; }
        public override double Area() => W * H;   // override implementasi base
    }

    internal class Circle : Shape
    {
        public double R { get; }
        public Circle(double r) { R = r; }
        public override double Area() => Math.PI * R * R;
    }

    internal static class Program
    {
        private static void Main()
        {
            Shape s1 = new Rect(3, 4);           // referensi base menunjuk objek turunan
            Shape s2 = new Circle(2);
            Console.WriteLine(s1.Area());        // memanggil Rect.Area()
            Console.WriteLine(s2.Area());        // memanggil Circle.Area()
        }
    }
}
