using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1365.HowManyNumbersAreSmallerThantheCurrentNumber
{
    public class Solution
    {
        public int[] SmallerNumbersThanCurrent(int[] nums)
        {
            int[] buckets = new int[102];

            foreach(int num in nums)
            {
                buckets[num]++;
            }

            for (int i = 1; i < buckets.Length; i++)
            {
                buckets[i] += buckets[i - 1];
            }

            int[] res = new int[nums.Length];
            for (int i = 0; i < res.Length; i++)
            {
                if (nums[i] == 0)
                {
                    res[i] = 0;
                }
                else
                {
                    res[i] = buckets[nums[i] - 1];
                }
            }
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

        int[] nums = { 8, 1, 2, 2, 3 }; // input example
        int[] result = solution.SmallerNumbersThanCurrent(nums);

        Console.WriteLine("Result: " + string.Join(", ", result));
        }
    }
}
