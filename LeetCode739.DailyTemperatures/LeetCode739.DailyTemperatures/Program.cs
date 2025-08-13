using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode739.DailyTemperatures
{
    public class Solution
    {
        public int[] DailyTemperatures(int[] temperatures)
        {
            if (temperatures == null || temperatures.Length == 0)return new int[0];
            int[] result = new int[temperatures.Length];
            Stack<int> stack = new Stack<int>();

            for (int i = 0; i < temperatures.Length; i++)
            {
                while (stack.Count > 0 && temperatures[i] > temperatures[stack.Peek()])
                {
                    int prev = stack.Pop();
                    result[prev] = i - prev;
                }
                stack.Push(i);
            }
            return result;
            
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            int[] input = { 73, 74, 75, 71, 69, 72, 76, 73 };
            int[] output = sol.DailyTemperatures(input);

            Console.WriteLine("Input temperatures: " + string.Join(", ", input));
            Console.WriteLine("Days to wait:       " + string.Join(", ", output));
        }
    }
}
