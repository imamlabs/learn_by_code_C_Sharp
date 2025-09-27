// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: OOP_Concept_SimpleObject.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Memperlihatkan konsep OOP dasar: class (blueprint), object (instance), state & behavior.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.OOP  // mendeklarasikan namespace 'Batch2.OOP'
{  // awal blok kode
    // 'class' mendefinisikan *blueprint* untuk objek: field (state) + method (behavior).  baris kode C# — makna spesifik tergantung konteks blok
    internal class Counter  // mendefinisikan class 'Counter'
    {  // awal blok kode
        private int _value;                 // field private menampung state  baris kode C# — makna spesifik tergantung konteks blok

        public void Increment()             // method publik mengubah state  baris kode C# — makna spesifik tergantung konteks blok
        {  // awal blok kode
            _value++;  // baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode

        public int Value => _value;         // property read-only (expression-bodied) untuk mengakses state  baris kode C# — makna spesifik tergantung konteks blok
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            var c = new Counter();          // 'new' membuat object (instance) dari blueprint 'Counter'  baris kode C# — makna spesifik tergantung konteks blok
            c.Increment();                  // panggil perilaku -> _value bertambah  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(c.Value);     // tampilkan state saat ini  mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
