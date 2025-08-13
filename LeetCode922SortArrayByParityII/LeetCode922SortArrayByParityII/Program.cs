using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode922SortArrayByParityII
{
    public class Solution
    {
        public int[] SortArrayByParityII(int[] nums)
        {
            int i = 0;
            int j = 1;

            while (j < nums.Length && i < nums.Length)
            {
                while (i < nums.Length && nums[i] % 2 == 0)
                {
                    i += 2;
                }

                while (j < nums.Length && nums[j] % 2 == 1)
                {
                    j += 2;
                }

                if (i < nums.Length && j < nums.Length)
                {
                    int tmp = nums[i];
                    nums[i] = nums[j];
                    nums[j] = tmp;
                }
            }
            return nums;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 5, 4, 9, 8, 6 };
            Solution solution = new Solution();
            int[] res = solution.SortArrayByParityII(arr);
            Console.WriteLine(string.Join(", ", res));
        }
    }
}
