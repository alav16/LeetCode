using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeetCode169.MajorityElementBoyer_Moore;

namespace LeetCode169.MajorityElementBoyer_Moore
{
    public class Solution
    {
        public int MajorityElement(int[] nums)
        {
            int candidate = nums[0];
            int count = 1;

            for (int i = 1; i < nums.Length; i++)
            {
                if (count == 0)
                {
                    candidate = nums[i];
                    count = 1;
                }
                else if (nums[i] == candidate)
                {
                    count++;
                }
                else
                {
                    count--;
                }
            }

            return candidate;
        }
    }
   
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 2, 2, 1, 1, 1, 2, 2 };
            Solution solution = new Solution();
            int res = solution.MajorityElement(nums);
            Console.WriteLine(res);
        }
    }
}
