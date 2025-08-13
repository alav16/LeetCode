using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode169.MajorityElement
{
    public class Solution
    {
        public int MajorityElement(int[] nums)
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();
            int maj = nums.Length / 2;

            foreach (int num in nums)
            {
                if (!dic.ContainsKey(num))
                {
                    dic[num] = 0;
                }
                dic[num]++;

                if (dic[num] > maj)
                {
                    return num;
                }
            }
            return -1;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 2, 2, 1, 1, 1, 2, 2 };
            Solution solution = new Solution();
            int res = solution.MajorityElement(nums);
            Console.WriteLine(res);
        }
    }
}
