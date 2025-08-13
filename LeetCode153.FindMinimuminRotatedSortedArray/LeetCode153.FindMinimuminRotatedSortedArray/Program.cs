using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode153.FindMinimuminRotatedSortedArray
{
    public class Solution
    {
        public int FindMin(int[] nums)
        {
            int left = 0;
            int right = nums.Length - 1;
            int res = int.MaxValue;

            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (nums[left] <= nums[mid])
                {
                    res = Math.Min(res, nums[left]);
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                    res = Math.Min(res, nums[mid]);
                }
            }
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 4, 5, 6, 7, 0, 1, 2 };
            Solution solution = new Solution();
            int res = solution.FindMin(nums);
            Console.WriteLine(res);
        }
    }
}
