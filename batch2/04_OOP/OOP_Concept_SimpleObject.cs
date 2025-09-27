// ============================================================
// File: OOP_Concept_SimpleObject.cs
// Tujuan: Memperlihatkan konsep OOP dasar: class (blueprint), object (instance), state & behavior.
// ============================================================

using System;

namespace Batch2.OOP
{
    // 'class' mendefinisikan *blueprint* untuk objek: field (state) + method (behavior).
    internal class Counter
    {
        private int _value;                 // field private menampung state

        public void Increment()             // method publik mengubah state
        {
            _value++;
        }

        public int Value => _value;         // property read-only (expression-bodied) untuk mengakses state
    }

    internal static class Program
    {
        private static void Main()
        {
            var c = new Counter();          // 'new' membuat object (instance) dari blueprint 'Counter'
            c.Increment();                  // panggil perilaku -> _value bertambah
            Console.WriteLine(c.Value);     // tampilkan state saat ini
        }
    }
}
