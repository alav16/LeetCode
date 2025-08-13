using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode88.MergeSortedArray
{
    public class Solution
    {
        public void Merge(int[] nums1, int m, int[] nums2, int n)
        {
            int ind1 = m - 1;
            int ind2 = n - 1;
            int i = m + n - 1;

            while (ind1 >= 0 && ind2 >= 0)
            {
                if (nums1[ind1] >= nums2[ind2])
                {
                    nums1[i--] = nums1[ind1--];
                    
                }
                else
                {
                    nums1[i--] = nums2[ind2--];
                    
                }
            }

            while( ind2 >= 0)
            {
                nums1[i--] = nums2[ind2--];
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            int[] nums1 = new int[] { 1, 2, 3, 0, 0, 0 };
            int m = 3;
            int[] nums2 = new int[] { 2, 5, 6 };
            int n = 3;

            Console.WriteLine("Before merge:");
            Console.WriteLine("nums1: " + string.Join(", ", nums1));
            Console.WriteLine("nums2: " + string.Join(", ", nums2));

            solution.Merge(nums1, m, nums2, n);

            Console.WriteLine("\nAfter merge:");
            Console.WriteLine("nums1: " + string.Join(", ", nums1));
        }
    }
}
