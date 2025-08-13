using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode3.LongestSubstringWithoutRepeatingCharacters
{
    public class Solution
    {
        public int LengthOfLongestSubstring(string s)
        {
            Dictionary<char, int> dic = new Dictionary<char, int>();

            int left = 0;
            int right = 0;
            int max = 0;

            for (right = 0; right < s.Length; right++)
            {
                while (dic.ContainsKey(s[right]))
                {
                    dic.Remove(s[left]);
                    left++;
                }
                dic.Add(s[right], right);
                int curLength = right - left + 1;
                max = Math.Max(max, curLength);
            }
            return max;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկման օրինակներ LeetCode-ից
            string[] testCases = {
                "abcabcbb", // Ակնկալվող արդյունք՝ 3 ("abc")
                "bbbbb",    // Ակնկալվող արդյունք՝ 1 ("b")
                "pwwkew",   // Ակնկալվող արդյունք՝ 3 ("wke")
                "",         // Ակնկալվող արդյունք՝ 0 (դատարկ տող)
                "dvdf"      // Ակնկալվող արդյունք՝ 3 ("vdf")
            };

            foreach (string test in testCases)
            {
                int result = solution.LengthOfLongestSubstring(test);
                Console.WriteLine($"Տող: \"{test}\", Ամենաերկար ենթատողի երկարություն: {result}");
            }
        }
    }
}
