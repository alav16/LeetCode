using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode53.MaximumSubarray
{
    public class Solution
    {
        public int MaxSubArray(int[] nums)
        {
            if (nums == null || nums.Length == 0) return 0;
            return MaxSubArray1(nums, 0, nums.Length - 1);
        }

        private int CrossMaxSubArray(int[] nums, int left, int mid, int right)
        {
            int i = mid, sum = 0, leftSum = int.MinValue, rightSum = int.MinValue;
            int j = mid + 1;

            while (i >= left)
            {
                sum += nums[i];
                leftSum = Math.Max(leftSum, sum);
                i--;
            }

            sum = 0;
            while (j <= right)
            {
                sum += nums[j];
                rightSum = Math.Max(rightSum, sum);
                j++;
            }
            return leftSum + rightSum;
        }

        private int MaxSubArray1(int[] nums, int left, int right)
        {
            if (left == right) return nums[left];

            int mid = (left + right) / 2;

            int leftMax = MaxSubArray1(nums, left, mid);
            int rightMax =  MaxSubArray1(nums, mid + 1, right);
            int crossMax = CrossMaxSubArray(nums, left, mid, right);
            int maxOfHalf = Math.Max(leftMax, rightMax);
            return Math.Max(maxOfHalf, crossMax);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { -2, 1, -3, 4, -1, 2, 1, -5, 4 };
            Solution solution = new Solution();
            int res = solution.MaxSubArray(nums);
            Console.WriteLine(res);
        }
    }
}
