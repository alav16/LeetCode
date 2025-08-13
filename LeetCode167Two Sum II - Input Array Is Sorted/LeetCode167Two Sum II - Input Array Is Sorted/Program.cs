using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode167Two_Sum_II___Input_Array_Is_Sorted
{
    public class Solution
    {
        public int[] TwoSum(int[] numbers, int target)
        {
            int left = 0;
            int right = numbers.Length - 1;

            while (left < right)
            {
                int curSum = numbers[left] + numbers[right];

                if (curSum > target)
                {
                    right--;
                }
                else if(curSum < target)
                {
                    left++;
                }
                else
                {
                    return new int[] { left + 1, right + 1};
                }
            }
            return new int[0];
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 5, 6, 9 };
            int target = 8;
            Solution solution = new Solution();
            int[] res = solution.TwoSum(numbers, target);

            if (res.Length == 2)
            {
                Console.WriteLine($"indexes are: {res[0]}, {res[1]}");

                Console.WriteLine($"The numbers are: {numbers[res[0] - 1]}, {numbers[res[1] - 1]}");
            }
            else
            {
                Console.WriteLine("Not found");
            }
        }
    }
}
