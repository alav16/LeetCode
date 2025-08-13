using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode643.MaximumAverageSubarrayI
{
    public class Solution
    {
        public double FindMaxAverage(int[] nums, int k)
        {
            int sum = 0;

            for (int i = 0; i < k; i++)
            {
                sum += nums[i];
            }

            double maxSum = sum;

            for (int i = k; i < nums.Length; i++)
            {
                sum += nums[i] - nums[i - k];

                maxSum = Math.Max(maxSum, sum);
            }
            return maxSum;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 12, -5, -6, 50, 3 };
            int k = 4;

            Solution sol = new Solution();
            double result = sol.FindMaxAverage(nums, k);

            Console.WriteLine("Maximum average of subarray of length " + k + " is: " + result);
        }
    }
}
