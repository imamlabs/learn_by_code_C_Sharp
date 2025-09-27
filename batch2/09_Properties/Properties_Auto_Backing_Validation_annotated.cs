// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Properties_Auto_Backing_Validation.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Memahami auto-property, property dengan backing field, dan validasi di setter.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.Properties  // mendeklarasikan namespace 'Batch2.Properties'
{  // awal blok kode
    internal class Product  // mendefinisikan class 'Product'
    {  // awal blok kode
        // Auto-property: compiler membuat backing field tersembunyi.  baris kode C# — makna spesifik tergantung konteks blok
        public string Name { get; set; } = "";    // inisialisasi default ke string kosong  auto-property dengan getter & setter otomatis

        private decimal _price;                   // backing field eksplisit  baris kode C# — makna spesifik tergantung konteks blok
        public decimal Price                      // property dengan logika validasi  baris kode C# — makna spesifik tergantung konteks blok
        {  // awal blok kode
            get => _price;                        // ekspresi getter  baris kode C# — makna spesifik tergantung konteks blok
            set                                   // setter dengan validasi bisnis  baris kode C# — makna spesifik tergantung konteks blok
            {  // awal blok kode
                if (value < 0)                    // larang nilai negatif  baris kode C# — makna spesifik tergantung konteks blok
                    throw new ArgumentOutOfRangeException(nameof(Price));  // baris kode C# — makna spesifik tergantung konteks blok
                _price = value;                   // simpan nilai valid ke field  baris kode C# — makna spesifik tergantung konteks blok
            }  // akhir blok kode
        }  // akhir blok kode
    }  // akhir blok kode

    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            var p = new Product { Name = "Book", Price = 50m }; // inisialisasi object dengan object-initializer  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine($"{p.Name} - {p.Price:C}");       // format currency  mencetak teks ke konsol diikuti newline
            // p.Price = -1;                                    // contoh invalid -> akan throw exception  baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
