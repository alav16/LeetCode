using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1876.SubstringsofSizeThreewithDistinctCharacters
{
    public class Solution
    {
        public int CountGoodSubstrings(string s)
        {
            if (s.Length < 3)return 0;
            int count = 0;
            int[] freq = new int[26];

            for (int i = 0; i < 3; ++i)
            {
                freq[s[i] - 'a']++;
            }

            if (IsGoodString(freq))
            {
                count++;
            }

            for (int i = 3; i < s.Length; ++i)
            {
                freq[s[i - 3] - 'a']--;

                freq[s[i] - 'a']++;

                if (IsGoodString(freq))
                {
                    count++;
                }
            }
            return count;
        }

        private bool IsGoodString(int[] freq)
        {
            int count = 0;
            
            foreach (int i in freq)
            {
                if (i == 1)
                {
                    count++;
                }
                else if (i > 1)
                {
                    return false;
                }
            }
            return count == 3;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            Console.WriteLine(solution.CountGoodSubstrings("xyzzaz")); // Output: 1
            Console.WriteLine(solution.CountGoodSubstrings("aababcabc")); // Output: 4
            Console.WriteLine(solution.CountGoodSubstrings("a")); // Output: 0
        }
    }
}
