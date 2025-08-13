using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode845.LongestMountaininArray
{
    public class Solution
    {
        public int LongestMountain(int[] arr)
        {
            if (arr == null || arr.Length == 0) return 0;
            if (arr.Length < 3)return 0;
          
            int max = 0;
            for (int i = 1; i < arr.Length - 1; i++)
            {
                if ( arr[i] > arr[i - 1] && arr[i] > arr[i + 1] )
                {
                    int left = i - 1;
                    int right = i + 1;

                    while (left > 0 && arr[left] > arr[left - 1])
                    {
                        left--;
                    }

                    while (right < arr.Length && arr[right] <  arr[right - 1])
                    {
                        right++;
                    }

                    int curLength = right - left;

                    max  = Math.Max(max, curLength);
                }
                
            }
            return max;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            int[][] tests = new int[][]
            {
                new int[] { 2, 1, 4, 7, 3, 2, 5 }, // Expected: 5
                new int[] { 2, 2, 2 },              // Expected: 0
                new int[] { 1, 2, 3 },              // Expected: 0
                new int[] { 1, 2, 3, 2, 1 },        // Expected: 5
                new int[] { },                       // Expected: 0
            };

            foreach (var test in tests)
            {
                int result = sol.LongestMountain(test);
                Console.WriteLine($"Input: [{string.Join(", ", test)}]");
                Console.WriteLine($"Longest mountain length: {result}");
                Console.WriteLine();
            }
        }
    }
}
