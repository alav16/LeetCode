using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode33.SearchinRotatedSortedArray
{
    public class Solution
    {
        public int Search(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            int mid;

            while (left <= right)
            {
                //mid = left + (right - left) / 2;

                mid = (left + right) / 2;

                if (nums[mid] == target)
                {
                    return mid;
                }

                if(nums[left] <= nums[mid])
                {
                    if (nums[left] <= target && target < nums[mid])
                    {
                        right = mid - 1;
                    }
                    else
                    {
                        left = mid + 1;
                    }
                }

                else
                {
                    if (nums[mid] < target && target <= nums[right])
                    {
                        left = mid + 1;
                    }
                    else
                    {
                        right = mid - 1;
                    }
                }
            }
            return -1;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 8, 9, 0, 1, 2, 3, 4, 5, 6, 7};

            var solution = new Solution();
            int res = solution.Search(nums, 0);
            Console.WriteLine($"{res}");
        }
    }
}
