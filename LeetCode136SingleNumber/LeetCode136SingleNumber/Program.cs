using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode136SingleNumber
{
    public class Solution
    {
        public int SingleNumber(int[] nums)
        {
            int single = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                single = single ^ nums[i];
            }
            return single;

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 5, 5, 4, 2, 1 };
            Solution s = new Solution();
            int res = s.SingleNumber(nums);
            Console.WriteLine(res);
        }
    }
}
