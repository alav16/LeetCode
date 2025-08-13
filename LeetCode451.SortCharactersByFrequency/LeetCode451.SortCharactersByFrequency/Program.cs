using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode451.SortCharactersByFrequency
{
    public class Solution
    {
        public string FrequencySort(string s)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();
            foreach(char c in s)
            {
                if (!freq.ContainsKey(c))
                {
                    freq[c] = 0;
                }
                freq[c]++;
            }

            var sorted = freq.OrderByDescending (x => x.Value).ThenBy(x => x.Key);

            StringBuilder res = new StringBuilder();
            foreach(var p  in sorted)
            {
                res.Append(p.Key, p.Value);
            }
            return res.ToString();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            string input1 = "tree";
            Console.WriteLine($"Input: {input1}");
            Console.WriteLine($"Output: {solution.FrequencySort(input1)}");

            string input2 = "cccaaa";
            Console.WriteLine($"Input: {input2}");
            Console.WriteLine($"Output: {solution.FrequencySort(input2)}");

            string input3 = "Aabb";
            Console.WriteLine($"Input: {input3}");
            Console.WriteLine($"Output: {solution.FrequencySort(input3)}");
        }
    }
}
