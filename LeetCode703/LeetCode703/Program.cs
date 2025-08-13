using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode703
{
    public class KthLargest
    {
        private readonly int _k;
        private readonly List<int> minHeap;

        public KthLargest(int k, int[] nums)
        {
            _k = k;
            minHeap = new List<int>();

            foreach (var num in nums)
            {
                Add(num);
            }
        }

        public int Add(int val)
        {
            if (minHeap.Count < _k)
            {
                HeapPush(val);
            }
            else if (val > minHeap[0])
            {
                HeapPop();
                HeapPush(val);
            }

            return minHeap[0];
        }

        private void HeapPush(int val)
        {
            minHeap.Add(val);
            int i = minHeap.Count - 1;
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (minHeap[i] >= minHeap[parent]) break;

                Swap(i, parent);
                i = parent;
            }
        }

        private int HeapPop()
        {
            int min = minHeap[0];
            int last = minHeap[minHeap.Count - 1];
            minHeap.RemoveAt(minHeap.Count - 1);
            if (minHeap.Count == 0) return min;

            minHeap[0] = last;
            int i = 0;

            while (true)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int smallest = i;

                if (left < minHeap.Count && minHeap[left] < minHeap[smallest])
                {
                    smallest = left;
                }
                if (right < minHeap.Count && minHeap[right] < minHeap[smallest])
                {
                    smallest = right;
                }
                if (smallest == i) break;

                Swap(i, smallest);
                i = smallest;
            }

            return min;
        }

        private void Swap(int i, int j)
        {
            int temp = minHeap[i];
            minHeap[i] = minHeap[j];
            minHeap[j] = temp;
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
