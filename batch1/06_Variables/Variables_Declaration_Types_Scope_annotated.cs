using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.Variables  // mendeklarasikan namespace 'Batch1.Variables' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            int count = 10;  // mendeklarasikan dan menginisialisasi variabel 'count' dengan nilai 10
            double price = 12.99;  // mendeklarasikan dan menginisialisasi variabel 'price' dengan nilai 12.99
            char initial = 'I';  // mendeklarasikan dan menginisialisasi variabel 'initial' dengan nilai 'I'
            bool active = true;  // mendeklarasikan dan menginisialisasi variabel 'active' dengan nilai true
            string name = "Imam";  // mendeklarasikan dan menginisialisasi variabel 'name' dengan nilai "Imam"
            count = count + 5;  // baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
            const double Pi = 3.14159;  // baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
            var message = "Hello";  // mendeklarasikan dan menginisialisasi variabel 'message' dengan nilai "Hello"
            Console.WriteLine($"{name} | {initial} | active={active} | price={price} | Pi={Pi} | count={count} | msg={message}");  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
