using System;  // mengimpor namespace 'System' agar tipe/anggota di dalamnya bisa dipakai langsung

namespace Batch1.Arrays  // mendeklarasikan namespace 'Batch1.Arrays' untuk mengelompokkan tipe
{  // awal blok kode
    internal static class Program  // mendefinisikan class 'Program'
    {  // awal blok kode
        private static void Main()  // titik masuk program (method Main), return: void, parameter: tanpa parameter
        {  // awal blok kode
            int[] nums = { 10, 20, 30, 40 };  // baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
            Console.WriteLine(nums.Length);  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(nums[0]);  // mencetak teks ke konsol diikuti newline
            foreach (int n in nums)  // baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
            {  // awal blok kode
                Console.Write($"{n} ");  // mencetak teks ke konsol tanpa newline
            }  // akhir blok kode
            Console.WriteLine();  // mencetak teks ke konsol diikuti newline
            int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 } };  // baris kode C# — fungsi spesifiknya kontekstual terhadap blok ini
            Console.WriteLine(grid.GetLength(0));  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(grid.GetLength(1));  // mencetak teks ke konsol diikuti newline
            Console.WriteLine(grid[1, 2]);  // mencetak teks ke konsol diikuti newline
        }  // akhir blok kode
    }  // akhir blok kode
}  // akhir blok kode
