// ============================================================
// File: Methods_Basics_Return.cs
// Tujuan: Memahami deklarasi method, pemanggilan, nilai balik, dan overloading sederhana.
// ============================================================

using System; // gunakan Console

namespace Batch2.Methods
{
    internal static class MethodsBasics
    {
        // Method 'Add' bertipe 'int' yang mengembalikan penjumlahan dua int.
        // Parameter (a, b) bertipe int; parameter adalah *input* untuk method.
        private static int Add(int a, int b)
        {
            int result = a + b;   // hitung hasil; variabel lokal hanya hidup selama eksekusi method
            return result;        // 'return' mengembalikan nilai ke pemanggil dan menghentikan eksekusi method
        }

        // Method 'Say' tidak mengembalikan nilai (void) — hanya melakukan efek samping: menulis ke konsol.
        private static void Say(string message)
        {
            Console.WriteLine(message); // panggil API Console untuk mencetak ke layar
        }

        private static void Main()
        {
            int sum = Add(2, 3);                  // panggil method dengan argumen; hasil ditampung ke variabel 'sum'
            Console.WriteLine($"sum = {sum}");    // tampilkan hasil

            Say("Hello from method!");            // panggil method bertipe void; tidak ada nilai balik
        }
    }
}
