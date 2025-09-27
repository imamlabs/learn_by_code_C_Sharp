// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Class_Definition_Ctor_Methods.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Definisi kelas dengan konstruktor, method instance, dan state.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.ClassesObjects  // mendeklarasikan namespace 'Batch2.ClassesObjects'
{  // awal blok kode
    internal class Person  // mendefinisikan class 'Person'
    {  // awal blok kode
        // Field privat untuk menyimpan state internal (enkapsulasi).  baris kode C# — makna spesifik tergantung konteks blok
        private string _name;  // baris kode C# — makna spesifik tergantung konteks blok
        private int _age;  // baris kode C# — makna spesifik tergantung konteks blok

        // Konstruktor dipanggil saat 'new Person(...)' untuk menginisialisasi state awal.  baris kode C# — makna spesifik tergantung konteks blok
        public Person(string name, int age)  // baris kode C# — makna spesifik tergantung konteks blok
        {  // awal blok kode
            _name = name;   // 'this' implisit pada C# ketika tidak terjadi benturan nama  baris kode C# — makna spesifik tergantung konteks blok
            _age = age;  // baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode

        // Method instance: bekerja pada state milik objek yang sama.  baris kode C# — makna spesifik tergantung konteks blok
        public void Birthday()  // method 'Birthday' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            _age++;         // menambah usia setahun  baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode

        // Method yang mengembalikan representasi string dari object.  baris kode C# — makna spesifik tergantung konteks blok
        public string Describe()  // method 'Describe' mengembalikan 'string', parameter: tanpa parameter
        {  // awal blok kode
            return $"{_name} ({_age})";  // mengembalikan nilai/keluar dari method
        }  // akhir blok kode
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            var p = new Person("Imam", 30); // buat object  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(p.Describe()); // "Imam (30)"  mencetak teks ke konsol diikuti newline
            p.Birthday();                    // update state  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(p.Describe()); // "Imam (31)"  mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
