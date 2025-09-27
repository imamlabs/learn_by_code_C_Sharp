// ============================================================
// File: Class_Definition_Ctor_Methods.cs
// Tujuan: Definisi kelas dengan konstruktor, method instance, dan state.
// ============================================================

using System;

namespace Batch2.ClassesObjects
{
    internal class Person
    {
        // Field privat untuk menyimpan state internal (enkapsulasi).
        private string _name;
        private int _age;

        // Konstruktor dipanggil saat 'new Person(...)' untuk menginisialisasi state awal.
        public Person(string name, int age)
        {
            _name = name;   // 'this' implisit pada C# ketika tidak terjadi benturan nama
            _age = age;
        }

        // Method instance: bekerja pada state milik objek yang sama.
        public void Birthday()
        {
            _age++;         // menambah usia setahun
        }

        // Method yang mengembalikan representasi string dari object.
        public string Describe()
        {
            return $"{_name} ({_age})";
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            var p = new Person("Imam", 30); // buat object
            Console.WriteLine(p.Describe()); // "Imam (30)"
            p.Birthday();                    // update state
            Console.WriteLine(p.Describe()); // "Imam (31)"
        }
    }
}
