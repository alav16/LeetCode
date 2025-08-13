using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode55.JumpGame
{
    public class Solution
    {
        public bool CanJump(int[] nums)
        {
            if (nums == null || nums.Length == 0)return false;
            if (nums.Length == 1) return true;

            Queue<int> queue = new Queue<int>();
            HashSet<int> seen = new HashSet<int>();
            queue.Enqueue(0);

            while (queue.Count > 0)
            {
                int index = queue.Dequeue();
                if (index >= nums.Length - 1) return true;
                if (seen.Contains(index)) continue;
                seen.Add(index);

                for (int i = 0; i <= nums[index]; i++)
                {
                    int next = index + i;
                    if (!seen.Contains(next) && next < nums.Length)
                    {
                        queue.Enqueue(next);
                    }
                }
            }
            return false;
        }

        //public bool CanJump(int[] nums)   // Greedy algorithm
        //{
        //    int maxReach = 0;
        //    for (int i = 0; i < nums.Length; i++)
        //    {
        //        if (i > maxReach)
        //        {
        //            return false;
        //        }
        //        maxReach = Math.Max(maxReach, i + nums[i]);
        //    }
        //    return true;
        //}
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            int[] nums1 = { 2, 3, 1, 1, 4 };
            int[] nums2 = { 3, 2, 1, 0, 4 };

            Console.WriteLine("CanJump(nums1): " + sol.CanJump(nums1)); // true
            Console.WriteLine("CanJump(nums2): " + sol.CanJump(nums2)); // false
        }
    }
}
