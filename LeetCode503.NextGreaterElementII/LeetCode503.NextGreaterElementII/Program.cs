using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode503.NextGreaterElementII
{
    public class Solution
    {
        public int[] NextGreaterElements(int[] nums)
        {
            if (nums == null || nums.Length == 0) return new int[0];

            Stack<int> stack = new Stack<int>();
            int[] res = new int[nums.Length];

            for (int i = 0; i < nums.Length; i++)
            {
                res[i] = -1;
            }

            for (int i = 0; i < nums.Length * 2; i++)
            {
                int index = i % nums.Length;
                while (stack.Count > 0 && nums[index] > nums[stack.Peek()])
                {
                    int prevIndex = stack.Pop();
                    res[prevIndex] = nums[index];
                }

                if (i < nums.Length)
                {
                   stack.Push(index);
                }
            }
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            int[] input = { 1, 2, 1 };
            int[] result = sol.NextGreaterElements(input);

            Console.WriteLine("Input: " + string.Join(", ", input));
            Console.WriteLine("Next greater elements: " + string.Join(", ", result));
        }
    }
}
