using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1456.MaximumNumberofVowelsinaSubstringofGiven
{
    public class Solution
    {
        public int MaxVowels(string s, int k)
        {
            int count = 0;
            HashSet<char> vowels = new HashSet<char>() { 'a', 'e', 'i', 'o', 'u' };

            for (int i = 0; i < k; i++)
            {
                if (vowels.Contains(s[i]))
                {
                    count++;
                }
            }

            int max = count;

            for (int i = k; i < s.Length; i++)
            {
                if (vowels.Contains(s[i - k]))
                {
                    count--;
                }

                if (vowels.Contains(s[i]))
                {
                    count++;
                }
                max = Math.Max(max, count);
            }
            return max;

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            string input = "abciiidef";
            int k = 3;

            int result = sol.MaxVowels(input, k);

            Console.WriteLine($"Maximum number of vowels in any substring of length {k}: {result}");
        }
    }
}
