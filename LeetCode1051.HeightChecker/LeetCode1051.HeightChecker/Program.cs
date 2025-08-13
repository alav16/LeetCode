using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1051.HeightChecker
{
    public class Solution
    {
        public int HeightChecker(int[] heights)
        {
            int[] count = new int[101];

            foreach (int num in heights)
            {
                count[num]++;
            }

            int res = 0;
            int id = 0;

            for (int i = 0; i < heights.Length; i++)
            {
                while (count[id] == 0) id++;

                if (heights[i] == id)
                {
                    count[id]--;
                }
                else
                {
                    res++;
                    count[id]--;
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

            int[] heights = { 1, 1, 4, 2, 1, 3 }; // input example
            int result = solution.HeightChecker(heights);

            Console.WriteLine("Number of students in wrong positions: " + result);
        }
    }
}
