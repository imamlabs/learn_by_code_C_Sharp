using System;  // mengimpor namespace 'System'
namespace Batch2.Methods  // mendeklarasikan namespace 'Batch2.Methods'
{  // awal blok kode
    internal static class MethodsBasics  // mendefinisikan class 'MethodsBasics'
    {  // awal blok kode
        private static int Add(int a, int b) { int result = a + b; return result; }  // baris kode C# — makna spesifik tergantung konteks blok
        private static void Say(string message) { Console.WriteLine(message); }  // mencetak teks ke konsol diikuti newline
        private static void Main()  // titik masuk program 'Main' mengembalikan 'void', parameter: tanpa parameter
        {  // awal blok kode
            // Panggil Add dan cetak hasilnya  baris kode C# — makna spesifik tergantung konteks blok
            int sum = Add(2,3);  // deklarasi + inisialisasi variabel 'sum' dengan nilai Add(2,3)
            Console.WriteLine($"sum = {sum}");  // mencetak teks ke konsol diikuti newline
            // Panggil Say: efek samping output  baris kode C# — makna spesifik tergantung konteks blok
            Say("Hello from method!");  // baris kode C# — makna spesifik tergantung konteks blok
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
