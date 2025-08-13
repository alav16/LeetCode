using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode34FindFirstandLastPositionofElementinSortedArray
{
    public class Solution
    {
        public int[] SearchRange(int[] nums, int target)
        {
            int left = FindLeftBound(nums, target);
            int right = FindRightBound(nums, target);

            return new int[] { left, right };
        }

        private int FindLeftBound(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            int index = -1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (nums[mid] == target)
                {
                    index =  mid;
                    right = mid - 1;
                }
                else if(nums[mid] < target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return index;
        }
        private int FindRightBound(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            int index = -1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (nums[mid] == target)
                {
                    index = mid;
                    left = mid + 1;
                }
                else if (nums[mid] < target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return index;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 3, 3, 4, 5, 5, 5, 6 };

            int target = 5;

            var solution = new Solution();

            int[] res = solution.SearchRange(arr, target);

            foreach(int i in res)
            {
                Console.WriteLine($"{i}");
            }
        }
    }
}
