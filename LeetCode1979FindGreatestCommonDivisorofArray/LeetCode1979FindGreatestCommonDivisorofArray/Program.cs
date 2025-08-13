using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1979FindGreatestCommonDivisorofArray
{
    public class Solution
    {
        public int FindGCD(int[] nums)
        {
            int max = nums[0];
            int min = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] > max)
                {
                    max = nums[i];
                }

                if (nums[i] < min)
                {
                    min = nums[i];
                }
            }

            while (min > 0)
            {
                int tmp = min;
                min = max % min;
                max = tmp;
            }
            
            return max;
        }
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 2, 5, 6, 9, 10 };
            Solution solution = new Solution();
            var res = solution.FindGCD(nums);
            Console.WriteLine(res);
        }
    }
}
