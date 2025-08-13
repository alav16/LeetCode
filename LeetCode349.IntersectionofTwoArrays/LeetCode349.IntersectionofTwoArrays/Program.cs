using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode349.IntersectionofTwoArrays
{
    public class Solution
    {
        public int[] Intersection(int[] nums1, int[] nums2)
        {
            HashSet<int> set = new HashSet<int>();
            HashSet<int> set1 = new HashSet<int>();

            foreach (int num in nums1)
            {
                set.Add(num);
            }

            foreach (int num in nums2)
            {
                if (set.Contains(num))
                {
                    set1.Add(num);
                }
            }
            
            return set1.ToArray();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            int[] nums1 = { 1, 2, 3, 5, 5 };
            int[] num2 = { 2, 2, 5 };
            int[] res = solution.Intersection(nums1, num2);

            foreach(var i in res)
            {
                Console.WriteLine(i);
            }
        }
    }
}
