using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeretCode189.RotateArray
{
    public class Solution
    {
        public void Rotate(int[] nums, int k)
        {
            k = k % nums.Length;

            Reverse(nums, 0, nums.Length - 1);
            Reverse(nums, 0, k - 1);
            Reverse(nums, k, nums.Length - 1);
        }
        private void Reverse(int[] nums, int left, int right)
        {
            while(left < right)
            {
                (nums[left], nums[right]) = (nums[right], nums[left]);
                left++;
                right--;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            int[] nums = { 1, 2, 3, 4, 5, 6, 7 };
            int k = 3;

            Console.WriteLine("Before rotation: " + string.Join(", ", nums));
            solution.Rotate(nums, k);
            Console.WriteLine("After rotation: " + string.Join(", ", nums));

            // Expected output:
            // Before rotation: 1, 2, 3, 4, 5, 6, 7
            // After rotation: 5, 6, 7, 1, 2, 3, 4
        }
    }
}
