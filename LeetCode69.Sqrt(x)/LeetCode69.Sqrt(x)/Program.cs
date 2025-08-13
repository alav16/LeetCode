using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode69.Sqrt_x_
{
    public class Solution
    {
        public int MySqrt(int x)
        {
            if (x == 0) return 0;
            int left = 1;
            int right = x;
            int res = 0;

            while (left <= right)
            {
                long mid = left + (right - left) / 2;
                long square = mid * mid;

                if (square == x)
                {
                    return (int)mid;
                }
                else if (square < x)
                {
                    res = (int)mid;
                    left = (int)mid + 1;  
                }
                else
                {
                    right = (int)mid - 1;
                }
            }
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            int[] testInputs = { 0, 1, 4, 8, 10, 16, 100, 2147395599 };

            foreach (int x in testInputs)
            {
                int sqrt = solution.MySqrt(x);
                Console.WriteLine($"MySqrt({x}) = {sqrt}");
            }
            Console.ReadLine();
        }
    }
}
