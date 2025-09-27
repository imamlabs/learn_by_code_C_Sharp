// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Polymorphism_Virtual_Override.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Menunjukkan dispatch dinamis via 'virtual' dan 'override'.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Polymorphism  // mendeklarasikan namespace 'Batch2.Polymorphism'
{  // awal blok kode
    internal class Shape  // mendefinisikan class 'Shape'
    {  // awal blok kode
        // Tandai 'virtual' agar dapat di override di kelas turunan.  baris kode C# — makna spesifik tergantung konteks blok
        public virtual double Area() => 0;  // expression-bodied member (bentuk singkat dengan =>)
    }  // akhir blok kode

    internal class Rect : Shape  // mendefinisikan class 'Rect'
    {  // awal blok kode
        public double W { get; }  // baris kode C# — makna spesifik tergantung konteks blok
        public double H { get; }  // baris kode C# — makna spesifik tergantung konteks blok
        public Rect(double w, double h) { W = w; H = h; }  // baris kode C# — makna spesifik tergantung konteks blok
        public override double Area() => W * H;   // override implementasi base  baris kode C# — makna spesifik tergantung konteks blok
    }  // akhir blok kode

    internal class Circle : Shape  // mendefinisikan class 'Circle'
    {  // awal blok kode
        public double R { get; }  // baris kode C# — makna spesifik tergantung konteks blok
        public Circle(double r) { R = r; }  // baris kode C# — makna spesifik tergantung konteks blok
        public override double Area() => Math.PI * R * R;  // expression-bodied member (bentuk singkat dengan =>)
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            Shape s1 = new Rect(3, 4);           // referensi base menunjuk objek turunan  baris kode C# — makna spesifik tergantung konteks blok
            Shape s2 = new Circle(2);  // baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(s1.Area());        // memanggil Rect.Area()  mencetak teks ke konsol diikuti newline
            Console.WriteLine(s2.Area());        // memanggil Circle.Area()  mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
