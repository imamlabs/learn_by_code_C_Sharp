// ============================================================
// File: Properties_Auto_Backing_Validation.cs
// Tujuan: Memahami auto-property, property dengan backing field, dan validasi di setter.
// ============================================================

using System;

namespace Batch2.Properties
{
    internal class Product
    {
        // Auto-property: compiler membuat backing field tersembunyi.
        public string Name { get; set; } = "";    // inisialisasi default ke string kosong

        private decimal _price;                   // backing field eksplisit
        public decimal Price                      // property dengan logika validasi
        {
            get => _price;                        // ekspresi getter
            set                                   // setter dengan validasi bisnis
            {
                if (value < 0)                    // larang nilai negatif
                    throw new ArgumentOutOfRangeException(nameof(Price));
                _price = value;                   // simpan nilai valid ke field
            }
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            var p = new Product { Name = "Book", Price = 50m }; // inisialisasi object dengan object-initializer
            Console.WriteLine($"{p.Name} - {p.Price:C}");       // format currency
            // p.Price = -1;                                    // contoh invalid -> akan throw exception
        }
    }
}
