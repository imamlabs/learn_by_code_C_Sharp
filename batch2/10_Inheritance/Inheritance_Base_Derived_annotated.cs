// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Inheritance_Base_Derived.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Memahami pewarisan: 'Derived : Base' dan akses member.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Inheritance  // mendeklarasikan namespace 'Batch2.Inheritance'
{  // awal blok kode
    internal class Animal  // mendefinisikan class 'Animal'
    {  // awal blok kode
        public string Name { get; set; } = "";  // properti umum untuk semua hewan  auto-property dengan getter & setter otomatis
        public void Eat() => Console.WriteLine($"{Name} eats."); // perilaku umum  mencetak teks ke konsol diikuti newline
    }  // akhir blok kode

    internal class Dog : Animal  // mendefinisikan class 'Dog'
    {  // awal blok kode
        public void Bark() => Console.WriteLine("Woof!");        // perilaku spesifik Dog  mencetak teks ke konsol diikuti newline
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            var d = new Dog { Name = "Buddy" }; // Dog mewarisi properti 'Name'  baris kode C# — makna spesifik tergantung konteks blok
            d.Eat();                            // menggunakan method dari Base (Animal)  baris kode C# — makna spesifik tergantung konteks blok
            d.Bark();                           // method milik Dog sendiri  baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
