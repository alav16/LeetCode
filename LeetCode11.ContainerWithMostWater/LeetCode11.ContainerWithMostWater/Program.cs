using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode11.ContainerWithMostWater
{
    public class Solution
    {
        public int MaxArea(int[] height)
        {
            if (height == null || height.Length == 0) return 0;

            int max = 0;

            int left = 0;
            int right = height.Length - 1;

            while (left < right){
                int area = Math.Min(height[left], height[right]) * (right - left);
                max = Math.Max(max, area);

                if (height[left] < height[right])
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }
            return max;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            int[] heights1 = { 1, 8, 6, 2, 5, 4, 8, 3, 7 };
            int result1 = sol.MaxArea(heights1);
            Console.WriteLine("Max area (Example 1): " + result1); // Expected: 49

            int[] heights2 = { 1, 1 };
            int result2 = sol.MaxArea(heights2);
            Console.WriteLine("Max area (Example 2): " + result2); // Expected: 1

            int[] heights3 = { 4, 3, 2, 1, 4 };
            int result3 = sol.MaxArea(heights3);
            Console.WriteLine("Max area (Example 3): " + result3); // Expected: 16

            int[] heights4 = { 1, 2, 1 };
            int result4 = sol.MaxArea(heights4);
            Console.WriteLine("Max area (Example 4): " + result4); // Expected: 2
        }
    }
}
