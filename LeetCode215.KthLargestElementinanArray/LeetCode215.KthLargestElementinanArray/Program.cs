using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode215.KthLargestElementinanArray
{
    public class Solution
    {
        public int FindKthLargest(int[] nums, int k)
        {
            List<int> minHeap = new List<int>();

            foreach (int num in nums)
            {
                HeapPush(minHeap, num);
                if (minHeap.Count > k)
                {
                    HeapPop(minHeap);
                }
            }
            return minHeap[0];
        }

        private void HeapPush(List<int> minHeap, int val)
        {
            minHeap.Add(val);
            int i = minHeap.Count - 1;
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (minHeap[i] >= minHeap[parent]) break;

                Swap(minHeap, i, parent);

                i = parent;
            }
        }

        private void HeapPop(List<int> minHeap)
        {
            minHeap[0] = minHeap[minHeap.Count - 1];
            minHeap.RemoveAt(minHeap.Count - 1);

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

                Swap (minHeap, i, smallest);
                i = smallest;
            }
        }

        private void Swap(List<int> nums, int i, int j)
        {
            int tmp = nums[i];
            nums[i] = nums[j];
            nums[j] = tmp;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();


            int[] nums1 = { 3, 2, 1, 5, 6, 4 };
            int k1 = 2;
            int result1 = solution.FindKthLargest(nums1, k1);
            Console.WriteLine($"nums = [{string.Join(", ", nums1)}], k = {k1} → Result: {result1}");


            int[] nums2 = { 3, 2, 3, 1, 2, 4, 5, 5, 6 };
            int k2 = 4;
            int result2 = solution.FindKthLargest(nums2, k2);
            Console.WriteLine($"nums = [{string.Join(", ", nums2)}], k = {k2} → Result: {result2}");
        }
    }
}
