// ============================================================
// File: Members_Fields_Methods_Static.cs
// Tujuan: Memahami perbedaan anggota instance vs statis (class-wide).
// ============================================================

using System;

namespace Batch2.Members
{
    internal class MathCounter
    {
        // Anggota instance: setiap object punya salinan sendiri.
        private int _calls;                         // menghitung pemanggilan Add() pada *objek ini*

        // Anggota statis: milik kelas, shared oleh semua object.
        private static int _totalCalls;             // menghitung pemanggilan Add() dari *semua objek*

        public int Add(int a, int b)
        {
            _calls++;                               // naikkan penghitung objek
            _totalCalls++;                          // naikkan penghitung global kelas
            return a + b;
        }

        public int CallsForThisInstance => _calls;  // property hanya-baca untuk melihat _calls

        public static int TotalCalls => _totalCalls;// property statis untuk melihat akumulasi global
    }

    internal static class Program
    {
        private static void Main()
        {
            var m1 = new MathCounter();
            var m2 = new MathCounter();
            m1.Add(1,2); m1.Add(3,4);
            m2.Add(5,6);
            Console.WriteLine(m1.CallsForThisInstance); // 2
            Console.WriteLine(m2.CallsForThisInstance); // 1
            Console.WriteLine(MathCounter.TotalCalls);  // 3 (gabungan)
        }
    }
}
