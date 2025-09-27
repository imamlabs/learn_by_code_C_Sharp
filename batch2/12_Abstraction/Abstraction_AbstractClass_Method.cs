// ============================================================
// File: Abstraction_AbstractClass_Method.cs
// Tujuan: Menggunakan kelas 'abstract' untuk memaksa turunan menyediakan implementasi.
// ============================================================

using System;

namespace Batch2.Abstraction
{
    internal abstract class Transport       // tidak bisa di-instansiasi langsung
    {
        // Method abstract: tidak punya body; turunan wajib override.
        public abstract int Capacity();
        // Method non-abstract di abstract class: boleh ada implementasi bersama.
        public void Info() => Console.WriteLine($"Capacity = {Capacity()}");
    }

    internal class Bus : Transport
    {
        public override int Capacity() => 40; // Bus menentukan kapasitas
    }

    internal static class Program
    {
        private static void Main()
        {
            Transport t = new Bus();         // referensi base ke objek turunan
            t.Info();                        // memanggil implementasi di base yang menggunakan override
        }
    }
}
