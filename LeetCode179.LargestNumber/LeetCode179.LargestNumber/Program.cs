using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode179.LargestNumber
{
    public class Solution
    {
        public string LargestNumber(int[] nums)
        {
            string[] str = new string[nums.Length];
            for (int i = 0; i < nums.Length; i++)
            {
                str[i] = nums[i].ToString();
            }

            Array.Sort(str, new CustomComparer());

            if (str[0] == "0") return "0";

            return string.Join("", str);
        }
        private class CustomComparer : IComparer<string>
        {
            public int Compare(string x, string y)
            {
                string ord1 = x + y;
                string ord2 = y + x;
                return ord2.CompareTo(ord1);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            int[] nums = { 3, 30, 34, 5, 9 };
            string result = solution.LargestNumber(nums);

            Console.WriteLine("Largest number: " + result); // Output: 9534330
        }
    }
}
