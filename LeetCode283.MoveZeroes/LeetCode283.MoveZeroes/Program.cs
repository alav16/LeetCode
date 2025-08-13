using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode283.MoveZeroes
{
    public class Solution
    {
        public void MoveZeroes(int[] nums)
        {
            int j = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] != 0)
                {
                    nums[j] = nums[i];
                    j++;
                }
            }

            while (j < nums.Length)
            {
                nums[j] = 0;
                j++;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            int[] nums1 = { 0, 1, 0, 3, 12 };
            sol.MoveZeroes(nums1);
            Console.WriteLine("Result 1: " + string.Join(", ", nums1)); // Expected: 1, 3, 12, 0, 0

            int[] nums2 = { 0, 0, 1 };
            sol.MoveZeroes(nums2);
            Console.WriteLine("Result 2: " + string.Join(", ", nums2)); // Expected: 1, 0, 0

            int[] nums3 = { 1, 2, 3 };
            sol.MoveZeroes(nums3);
            Console.WriteLine("Result 3: " + string.Join(", ", nums3)); // Expected: 1, 2, 3

            int[] nums4 = { 0, 0, 0 };
            sol.MoveZeroes(nums4);
            Console.WriteLine("Result 4: " + string.Join(", ", nums4)); // Expected: 0, 0, 0
        }
    }
}
