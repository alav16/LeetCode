using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode442.FindAllDuplicatesinanArray
{
    public class Solution
    {
        public IList<int> FindDuplicates(int[] nums)
        {
            List<int> res = new List<int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int index = Math.Abs(nums[i]) - 1;

                if (nums[index] < 0)
                {
                    res.Add(index + 1);
                }
                nums[index] *= -1;
            }
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            int[] nums = { 4, 3, 2, 7, 8, 2, 3, 1 };
            IList<int> duplicates = solution.FindDuplicates(nums);

            Console.WriteLine("Duplicates:");
            foreach (int num in duplicates)
            {
                Console.WriteLine(num);
            }
        }
    }
}
