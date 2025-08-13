using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode45.JumpGameII
{
    public class Solution
    {
        public int Jump(int[] nums)
        {
            if (nums == null || nums.Length == 0) return -1;
            if (nums.Length == 1) return 0;

            Queue<(int index, int jumps)> queue = new Queue<(int, int)>();
            HashSet<int> visited = new HashSet<int>();
            queue.Enqueue((0, 0));

            while (queue.Count > 0)
            {
                var (index, jumps) = queue.Dequeue();
                if (index >= nums.Length - 1)return jumps;
                if (visited.Contains(index)) continue;
                visited.Add(index);

                for (int i = 0; i <= nums[index]; i++)
                {
                    int next = index + i;

                    if (next < nums.Length && !visited.Contains(next))
                    {
                        queue.Enqueue((next, jumps + 1));
                    }
                }
            }
            return -1;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            int[] nums = { 2, 3, 1, 1, 4 };
            int result = solution.Jump(nums);
            Console.WriteLine("Minimum jumps: " + result);
        }
    }
}
