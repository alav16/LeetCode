using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1306.JumpGameIII
{
    public class Solution
    {
        public bool CanReach(int[] arr, int start)
        {
            Queue<int> queue = new Queue<int>();
            HashSet<int> visited = new HashSet<int>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                int index = queue.Dequeue();
                if (index < 0 || index >= arr.Length) continue;
                if (visited.Contains(index)) continue;

                if (arr[index] == 0) return true;
                visited.Add(index);

                
                queue.Enqueue(index + arr[index]);
             
                queue.Enqueue(index - arr[index]);
               
            }
            return false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            int[] arr = { 4, 2, 3, 0, 3, 1, 2 }; // Example array
            int start = 5;

            bool canReach = solution.CanReach(arr, start);
            Console.WriteLine("Can reach 0: " + canReach); // Expected: True
        }
    }
}
