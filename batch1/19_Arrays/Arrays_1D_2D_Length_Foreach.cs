using System;

namespace Batch1.Arrays
{
    internal static class Program
    {
        private static void Main()
        {
            int[] nums = { 10, 20, 30, 40 };
            Console.WriteLine(nums.Length);
            Console.WriteLine(nums[0]);
            foreach (int n in nums)
            {
                Console.Write($"{n} ");
            }
            Console.WriteLine();
            int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 } };
            Console.WriteLine(grid.GetLength(0));
            Console.WriteLine(grid.GetLength(1));
            Console.WriteLine(grid[1, 2]);
        }
    }
}
