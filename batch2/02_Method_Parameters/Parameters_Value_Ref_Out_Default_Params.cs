// ============================================================
// File: Parameters_Value_Ref_Out_Default_Params.cs
// Tujuan: Menjelaskan passing by value (default), 'ref', 'out', default parameter, dan 'params' array.
// ============================================================

using System;

namespace Batch2.MethodParams
{
    internal static class Demo
    {
        // By value (default): perubahan pada 'x' di dalam method tidak memengaruhi variabel asli pemanggil.
        private static void IncrementByValue(int x)
        {
            x++;                               // hanya mengubah salinan lokal
        }

        // 'ref': mengizinkan method memodifikasi variabel pemanggil; harus diinisialisasi sebelum dipassing.
        private static void IncrementByRef(ref int x)
        {
            x++;                               // mengubah variabel asli di pemanggil
        }

        // 'out': untuk mengeluarkan nilai; variabel pemanggil tidak perlu diinisialisasi, tapi *wajib* di-set di method.
        private static void CreateFullName(string first, string last, out string full)
        {
            full = $"{first} {last}".Trim();   // assign ke out parameter sebelum method selesai
        }

        // Default parameter: 'sep' memiliki nilai default " , " jika argumen tidak diberikan.
        private static string JoinTwo(string a, string b, string sep = ", ")
        {
            return $"{a}{sep}{b}";
        }

        // 'params': memungkinkan jumlah argumen tak terbatas bertipe sama; dikemas sebagai array.
        private static int SumAll(params int[] numbers)
        {
            int total = 0;                     // akumulator
            foreach (var n in numbers)         // iterasi seluruh elemen array
                total += n;                    // tambahkan ke total
            return total;                      // kembalikan hasil
        }

        private static void Main()
        {
            int v = 1;                         // nilai awal
            IncrementByValue(v);               // tidak mengubah 'v'
            Console.WriteLine(v);              // tetap 1

            IncrementByRef(ref v);             // mengubah 'v' karena 'ref'
            Console.WriteLine(v);              // menjadi 2

            CreateFullName("Imam", "Fauzy", out string full);
            Console.WriteLine(full);           // "Imam Fauzy"

            Console.WriteLine(JoinTwo("A", "B"));          // gunakan default sep
            Console.WriteLine(JoinTwo("A", "B", " - "));   // override default

            Console.WriteLine(SumAll(1,2,3,4));            // total 10
        }
    }
}
