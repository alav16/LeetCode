using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode347.TopKFrequentElements
{
    public class Solution
    {
        public int[] TopKFrequent(int[] nums, int k)
        { 
            Dictionary<int, int> freq = new Dictionary<int, int>();

            foreach(int num in nums)
            {
                if (!freq.ContainsKey(num))
                {
                    freq[num] = 0;
                }
                freq[num]++;
            }

            List<int>[] bucket = new List<int>[nums.Length + 1];

            for (int i = 0; i < bucket.Length; i++)
            {
                bucket[i] = new List<int>();
            }

            foreach (var pair in freq)
            {
                bucket[pair.Value].Add(pair.Key);
            }

            int[] res = new int[k];
            int index = 0;

            for (int i = bucket.Length - 1; i >= 0 && index < k; i--)
            {
                foreach (var num in bucket[i])
                {
                    if (index < k)
                    {
                        res[index++] = num;
                    }
                }
            }
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            int[] nums = { 1, 1, 1, 2, 2, 3 };
            int k = 2;
            int[] result = solution.TopKFrequent(nums, k);
            Console.WriteLine(string.Join(", ", result));
        }
    }
}
