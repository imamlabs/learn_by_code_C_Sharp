// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Members_Fields_Methods_Static.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Memahami perbedaan anggota instance vs statis (class-wide).  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Members  // mendeklarasikan namespace 'Batch2.Members'
{  // awal blok kode
    internal class MathCounter  // mendefinisikan class 'MathCounter'
    {  // awal blok kode
        // Anggota instance: setiap object punya salinan sendiri.  baris kode C# — makna spesifik tergantung konteks blok
        private int _calls;                         // menghitung pemanggilan Add() pada *objek ini*  baris kode C# — makna spesifik tergantung konteks blok

        // Anggota statis: milik kelas, shared oleh semua object.  baris kode C# — makna spesifik tergantung konteks blok
        private static int _totalCalls;             // menghitung pemanggilan Add() dari *semua objek*  baris kode C# — makna spesifik tergantung konteks blok

        public int Add(int a, int b)  // method 'Add' mengembalikan 'int', parameter: int a, int b
        {  // awal blok kode
            _calls++;                               // naikkan penghitung objek  baris kode C# — makna spesifik tergantung konteks blok
            _totalCalls++;                          // naikkan penghitung global kelas  baris kode C# — makna spesifik tergantung konteks blok
            return a + b;  // mengembalikan nilai/keluar dari method
        }  // akhir blok kode

        public int CallsForThisInstance => _calls;  // property hanya-baca untuk melihat _calls  baris kode C# — makna spesifik tergantung konteks blok

        public static int TotalCalls => _totalCalls;// property statis untuk melihat akumulasi global  baris kode C# — makna spesifik tergantung konteks blok
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            var m1 = new MathCounter();  // deklarasi + inisialisasi variabel 'm1' dengan nilai new MathCounter()
            var m2 = new MathCounter();  // deklarasi + inisialisasi variabel 'm2' dengan nilai new MathCounter()
            m1.Add(1,2); m1.Add(3,4);  // baris kode C# — makna spesifik tergantung konteks blok
            m2.Add(5,6);  // baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(m1.CallsForThisInstance); // 2  mencetak teks ke konsol diikuti newline
            Console.WriteLine(m2.CallsForThisInstance); // 1  mencetak teks ke konsol diikuti newline
            Console.WriteLine(MathCounter.TotalCalls);  // 3 (gabungan)  mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
