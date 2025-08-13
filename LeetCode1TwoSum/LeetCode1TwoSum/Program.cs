using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1TwoSum
{
    public class Solution
    {
        public int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; ++i)
            {
                int difference = target - nums[i];
                if (dic.ContainsKey(difference))
                {
                    return new int[] 
                        { dic[difference], i };
                }
                //dic[nums[i]] = i;
                dic.Add(nums[i], i );
            }
            return new int[0];
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8 };

            int target = 14;
            Solution solution = new Solution();
            int[] res = solution.TwoSum(nums, target);

            if (res.Length == 2)
            {
                Console.WriteLine($"indexes are: {res[0]}, {res[1]}");
                Console.WriteLine($"The numbers are: {nums[res[0]]}, {nums[res[1]]}");
            }
            else
            {
                Console.WriteLine("Not found");
            }
        }
    }
}
