using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1539KthMissingPositiveNumber
{
    public class Solution
    {
        public int FindKthPositive(int[] arr, int k)
        {
            int left = 0;
            int right = arr.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int mis = arr[mid] - 1 - mid;
                if (mis < k)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return left + k;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 3, 4, 7, 10, 11 };
            int k = 5;
            Solution s = new Solution();
            int res = s.FindKthPositive(arr, k);
            Console.WriteLine(res);

        }
    }
}
