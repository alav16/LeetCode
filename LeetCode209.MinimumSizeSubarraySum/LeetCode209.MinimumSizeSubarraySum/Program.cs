using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode209.MinimumSizeSubarraySum
{
    public class Solution
    {
        public int MinSubArrayLen(int target, int[] nums)
        {
            int minLen = int.MaxValue;
            int minSum = 0;
            int left = 0;
            int right = 0;

            while (right < nums.Length)
            {
                minSum += nums[right];
                right++;

                while (minSum >= target)
                {
                    int curLen = right - left;

                    minLen = Math.Min(minLen, curLen);

                    minSum -= nums[left];
                    left++;
                }
            }
            return minLen == int.MaxValue ? 0 : minLen;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            int[] nums1 = { 2, 3, 1, 2, 4, 3 };
            int target1 = 7;
            Console.WriteLine(solution.MinSubArrayLen(target1, nums1)); // Output: 2

            int[] nums2 = { 1, 1, 1, 1, 1, 1, 1 };
            int target2 = 11;
            Console.WriteLine(solution.MinSubArrayLen(target2, nums2)); // Output: 0

            int[] nums3 = { 1, 4, 4 };
            int target3 = 4;
            Console.WriteLine(solution.MinSubArrayLen(target3, nums3)); // Output: 1
        }
    }
}
