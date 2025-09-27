// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Overloading_SameName_DifferentSignature.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Menunjukkan bahwa beberapa method boleh memakai nama sama  baris kode C# — makna spesifik tergantung konteks blok
//         selama *signature* berbeda (tipe/jumlah/urutan parameter).  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Overloading  // mendeklarasikan namespace 'Batch2.Overloading'
{  // awal blok kode
    internal static class MathUtil  // mendefinisikan class 'MathUtil'
    {  // awal blok kode
        private static int Area(int w, int h) => w * h;                 // persegi panjang (int)  method 'Area' mengembalikan 'int', parameter: int w, int h) => w * h;                 // persegi panjang (int

        private static double Area(double r) => Math.PI * r * r;        // lingkaran (double)  method 'Area' mengembalikan 'double', parameter: double r) => Math.PI * r * r;        // lingkaran (double

        private static double Area(double w, double h) => w * h;        // overload double  baris kode C# — makna spesifik tergantung konteks blok

        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            Console.WriteLine(Area(3, 4));      // panggil versi (int,int)  mencetak teks ke konsol diikuti newline
            Console.WriteLine(Area(2.5));       // panggil versi (double)  mencetak teks ke konsol diikuti newline
            Console.WriteLine(Area(3.2, 4.1));  // panggil versi (double,double)  mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
