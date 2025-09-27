// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Constructors_Default_Param_Overload_Chaining.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Menjelaskan konstruktor default, overload, dan chaining (: this(...)).  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Ctors  // mendeklarasikan namespace 'Batch2.Ctors'
{  // awal blok kode
    internal class Box  // mendefinisikan class 'Box'
    {  // awal blok kode
        public int W { get; }      // lebar (read-only auto-property)  baris kode C# — makna spesifik tergantung konteks blok
        public int H { get; }      // tinggi  baris kode C# — makna spesifik tergantung konteks blok

        // Konstruktor default: set nilai bawaan.  baris kode C# — makna spesifik tergantung konteks blok
        public Box() : this(1, 1)  // chaining: panggil konstruktor lain agar logika inisialisasi terpusat  baris kode C# — makna spesifik tergantung konteks blok
        {  // awal blok kode
        }  // akhir blok kode

        // Konstruktor dengan parameter: set nilai sesuai argumen.  baris kode C# — makna spesifik tergantung konteks blok
        public Box(int w, int h)  // baris kode C# — makna spesifik tergantung konteks blok
        {  // awal blok kode
            W = w;                 // tetapkan ke auto-property read-only (init pada ctor)  baris kode C# — makna spesifik tergantung konteks blok
            H = h;  // baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode

        public int Area() => W * H;  // expression-bodied member (bentuk singkat dengan =>)
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            var a = new Box();        // pakai default -> (1,1)  baris kode C# — makna spesifik tergantung konteks blok
            var b = new Box(3, 4);    // pakai parameter -> (3,4)  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(a.Area());  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(b.Area());  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
