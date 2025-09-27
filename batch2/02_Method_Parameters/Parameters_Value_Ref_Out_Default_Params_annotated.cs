// ============================================================  baris kode C# — makna spesifik tergantung konteks blok
// File: Parameters_Value_Ref_Out_Default_Params.cs  baris kode C# — makna spesifik tergantung konteks blok
// Tujuan: Menjelaskan passing by value (default), 'ref', 'out', default parameter, dan 'params' array.  baris kode C# — makna spesifik tergantung konteks blok
// ============================================================  baris kode C# — makna spesifik tergantung konteks blok

using System;  // mengimpor namespace 'System'

namespace Batch2.MethodParams  // mendeklarasikan namespace 'Batch2.MethodParams'
{  // awal blok kode
    internal static class Demo  // mendefinisikan class 'Demo'
    {  // awal blok kode
        // By value (default): perubahan pada 'x' di dalam method tidak memengaruhi variabel asli pemanggil.  baris kode C# — makna spesifik tergantung konteks blok
        private static void IncrementByValue(int x)  // method 'IncrementByValue' mengembalikan 'void', parameter: int x
        {  // awal blok kode
            x++;                               // hanya mengubah salinan lokal  baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode

        // 'ref': mengizinkan method memodifikasi variabel pemanggil; harus diinisialisasi sebelum dipassing.  baris kode C# — makna spesifik tergantung konteks blok
        private static void IncrementByRef(ref int x)  // method 'IncrementByRef' mengembalikan 'void', parameter: ref int x
        {  // awal blok kode
            x++;                               // mengubah variabel asli di pemanggil  baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode

        // 'out': untuk mengeluarkan nilai; variabel pemanggil tidak perlu diinisialisasi, tapi *wajib* di-set di method.  baris kode C# — makna spesifik tergantung konteks blok
        private static void CreateFullName(string first, string last, out string full)  // method 'CreateFullName' mengembalikan 'void', parameter: string first, string last, out string full
        {  // awal blok kode
            full = $"{first} {last}".Trim();   // assign ke out parameter sebelum method selesai  baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode

        // Default parameter: 'sep' memiliki nilai default " , " jika argumen tidak diberikan.  baris kode C# — makna spesifik tergantung konteks blok
        private static string JoinTwo(string a, string b, string sep = ", ")  // method 'JoinTwo' mengembalikan 'string', parameter: string a, string b, string sep = ", "
        {  // awal blok kode
            return $"{a}{sep}{b}";  // mengembalikan nilai/keluar dari method
        }  // akhir blok kode

        // 'params': memungkinkan jumlah argumen tak terbatas bertipe sama; dikemas sebagai array.  baris kode C# — makna spesifik tergantung konteks blok
        private static int SumAll(params int[] numbers)  // method 'SumAll' mengembalikan 'int', parameter: params int[] numbers
        {  // awal blok kode
            int total = 0;                     // akumulator  baris kode C# — makna spesifik tergantung konteks blok
            foreach (var n in numbers)         // iterasi seluruh elemen array  baris kode C# — makna spesifik tergantung konteks blok
                total += n;                    // tambahkan ke total  baris kode C# — makna spesifik tergantung konteks blok
            return total;                      // kembalikan hasil  mengembalikan nilai/keluar dari method
        }  // akhir blok kode

        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            int v = 1;                         // nilai awal  baris kode C# — makna spesifik tergantung konteks blok
            IncrementByValue(v);               // tidak mengubah 'v'  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(v);              // tetap 1  mencetak teks ke konsol diikuti newline

            IncrementByRef(ref v);             // mengubah 'v' karena 'ref'  baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(v);              // menjadi 2  mencetak teks ke konsol diikuti newline

            CreateFullName("Imam", "Fauzy", out string full);  // baris kode C# — makna spesifik tergantung konteks blok
            Console.WriteLine(full);           // "Imam Fauzy"  mencetak teks ke konsol diikuti newline

            Console.WriteLine(JoinTwo("A", "B"));          // gunakan default sep  mencetak teks ke konsol diikuti newline
            Console.WriteLine(JoinTwo("A", "B", " - "));   // override default  mencetak teks ke konsol diikuti newline

            Console.WriteLine(SumAll(1,2,3,4));            // total 10  mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
