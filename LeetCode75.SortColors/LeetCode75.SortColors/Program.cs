using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode75.SortColors
{
    public class Solution
    {
        public void SortColors(int[] nums)
        {
            int[] count = new int[3];
            foreach (int i in nums)
            {
                count[i]++;
            }

            int index = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < count[i]; j++)
                {
                    nums[index] = i;
                    index++;
                }
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 2, 0, 2, 1, 1, 0 };
            Solution s = new Solution();
            s.SortColors(nums);
            Console.WriteLine(string.Join(", ", nums));
        }
    }
}
