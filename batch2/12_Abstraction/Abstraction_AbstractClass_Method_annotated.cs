// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Abstraction_AbstractClass_Method.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Menggunakan kelas 'abstract' untuk memaksa turunan menyediakan implementasi.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Abstraction  // mendeklarasikan namespace 'Batch2.Abstraction'
{  // awal blok kode
    internal abstract class Transport       // tidak bisa di-instansiasi langsung  mendefinisikan class 'Transport'
    {  // awal blok kode
        // Method abstract: tidak punya body; turunan wajib override.  baris kode C# — makna spesifik tergantung konteks blok
        public abstract int Capacity();  // baris kode C# — makna spesifik tergantung konteks blok
        // Method non-abstract di abstract class: boleh ada implementasi bersama.  baris kode C# — makna spesifik tergantung konteks blok
        public void Info() => Console.WriteLine($"Capacity = {Capacity()}");  // mencetak teks ke konsol diikuti newline
    }  // akhir blok kode

    internal class Bus : Transport  // mendefinisikan class 'Bus'
    {  // awal blok kode
        public override int Capacity() => 40; // Bus menentukan kapasitas  baris kode C# — makna spesifik tergantung konteks blok
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            Transport t = new Bus();         // referensi base ke objek turunan  baris kode C# — makna spesifik tergantung konteks blok
            t.Info();                        // memanggil implementasi di base yang menggunakan override  baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
