using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode26RemoveDuplicatesfromSortedArray
{
    public class Solution
    {
        public int RemoveDuplicates(int[] nums)
        {
            int j = 1;
            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] != nums[i - 1])
                {
                    nums[j]= nums[i];
                    j++;
                }
            }
            return j;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 2, 2, 4, 5, 5, 8, 9 };

            Solution solution = new Solution();
            int res = solution.RemoveDuplicates(nums);
            Console.WriteLine(string.Join(",", nums));
            Console.WriteLine(res);
        }
    }
}
