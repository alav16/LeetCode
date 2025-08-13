using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode448.FindAllNumbersDisappearedinanArray
{
    public class Solution
    {
        public IList<int> FindDisappearedNumbers(int[] nums)
        {
            List<int> result = new List<int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int index = Math.Abs(nums[i]) - 1;
                if (nums[index] > 0)
                {
                    nums[index] *= -1;
                }
            }

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > 0)
                {
                    result.Add(i + 1);
                }
            }
            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var solution = new Solution();
            int[] nums = { 4, 3, 2, 7, 8, 2, 3, 1 };
            var missingNumbers = solution.FindDisappearedNumbers(nums);

            Console.WriteLine("Missing numbers:");
            foreach (var num in missingNumbers)
            {
                Console.Write(num + " ");
            }

        }
    }
}
