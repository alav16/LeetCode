using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode215QuickSelect
{
    public class Solution
    {
        private Random random = new Random();
        public int FindKthLargest(int[] nums, int k)
        {
            return QuickSelect(nums, 0, nums.Length - 1, nums.Length - k); 
        }

        private int QuickSelect(int[] nums, int left, int right, int k)
        {
            if (left == right) return nums[left];

            int[] pivotRange = Partition(nums, left, right);

            if (k >= pivotRange[0] && k <= pivotRange[1])
            {
                return nums[k];
            }
            else if (k < pivotRange[0])
            {
                return QuickSelect(nums, left, pivotRange[0] - 1, k);
            }
            else
            {
                return QuickSelect(nums, pivotRange[1] + 1, right, k);
            }
        }
        private int[] Partition(int[] nums, int left, int right)
        {
            int pivot = left + random.Next(right - left + 1);
            Swap(nums, pivot, right);

            int pivotVal = nums[right];

            int less = left;
            int equal = left;
            int greater = right;

            while (equal <= greater)
            {
                if (nums[equal] < pivotVal)
                {
                    Swap(nums, less, equal);
                    less++;
                    equal++;
                }
                else if (nums[equal] == pivotVal)
                {
                    equal++;
                }
                else
                {
                    Swap(nums, equal, greater);
                    greater--;
                }
            }
            return new int[] {less, greater};
        }

        private void Swap(int[]nums, int i, int j)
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

            // Օրինակ 1: nums = [3, 2, 1, 5, 6, 4], k = 2
            int[] nums1 = { 3, 2, 1, 5, 6, 4 };
            int k1 = 2;
            int result1 = solution.FindKthLargest(nums1, k1);
            Console.WriteLine($"nums = [{string.Join(", ", nums1)}], k = {k1} → Result: {result1}");       
        }
    }
}
