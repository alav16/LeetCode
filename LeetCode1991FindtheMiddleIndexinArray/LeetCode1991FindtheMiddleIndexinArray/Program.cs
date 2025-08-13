using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1991FindtheMiddleIndexinArray
{
    public class Solution
    {
        public int FindMiddleIndex(int[] nums)
        {
            int sumLeft = 0;
            int sumRight = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                sumRight += nums[i];
            }

            for (int i = 0; i < nums.Length; i++)
            {
                sumRight -= nums[i];

                if (sumLeft == sumRight)
                {
                    return i;
                }
                sumLeft += nums[i];
            }
            return -1;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 2, 3, -1, 8, 4 };
            Solution s = new Solution();
            int res = s.FindMiddleIndex(arr);
            Console.WriteLine(res);
        }
    }
}
