using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode217.ContainsDuplicate
{
    public class Solution
    {
        public bool ContainsDuplicate(int[] nums)
        {
            if (nums == null)return false;

            HashSet<int> seen = new HashSet<int>();

            foreach(int num in nums)
            {
                if (seen.Contains(num)) return true;
                seen.Add(num);
            }
            return false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            int[] nums1 = { 1, 2, 3, 4 };
            int[] nums2 = { 1, 2, 3, 1 };

            Console.WriteLine($"nums1 contains duplicates: {solution.ContainsDuplicate(nums1)}"); // False
            Console.WriteLine($"nums2 contains duplicates: {solution.ContainsDuplicate(nums2)}"); //
        }
    }
}
