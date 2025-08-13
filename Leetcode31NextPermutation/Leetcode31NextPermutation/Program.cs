using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Leetcode31NextPermutation
{
    public class Solution
    {
        public void NextPermutation(int[] nums)
        {
            int ind = -1;
            for (int i = nums.Length - 2; i >= 0; i--)
            {
                if (nums[i] < nums[i + 1])
                {
                    ind = i;
                    break;
                }
            }

            if (ind == -1)
            {
                Reverse(nums, 0, nums.Length - 1);
                return;
            }

            for (int i = nums.Length - 1; i > ind; i--)
            {
                if (nums[i] > nums[ind])
                {
                    Swap(nums, i, ind);
                    break;
                }
            }

            Reverse(nums, ind + 1, nums.Length - 1);
        }

        private void Swap(int[] nums, int i, int j)
        {
            int tmp = nums[i];
            nums[i] = nums[j];
            nums[j] = tmp;
        }

        private void Reverse(int[] nums, int start, int end)
        {
            while (start < end)
            {
                Swap(nums, start, end);
                start++;
                end--;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var solution = new Solution();
            int[] nums = { 8, 2, 3, 9, 4, 3, 2 };

            solution.NextPermutation(nums);

            Console.WriteLine(string.Join(", ", nums));
        }
    }
}