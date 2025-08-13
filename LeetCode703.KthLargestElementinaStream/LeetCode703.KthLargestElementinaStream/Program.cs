using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LeetCode703.KthLargestElementinaStream
{
    public class KthLargest
    {
        private readonly PriorityQueue<int, int> pri = new PriorityQueue<int, int>();
        private readonly int _k;

        public KthLargest(int k, int[] nums)
        {
            _k = k;
            foreach (var v in nums)
            {
                Add(v);
            }
        }

        public int Add(int val)
        {
            pri.Enqueue(val, val);
            while (pri.Count > _k)
            {
                pri.Dequeue();
            }
            return pri.Peek();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int k = 3;
            int[] nums = { 4, 5, 8, 2 };
            KthLargest kthLargest = new KthLargest(k, nums);

            Console.WriteLine(kthLargest.Add(3)); 
            Console.WriteLine(kthLargest.Add(5));
            Console.WriteLine(kthLargest.Add(10));
            Console.WriteLine(kthLargest.Add(9));
            Console.WriteLine(kthLargest.Add(4));
        }
    }
}
