using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode409.LongestPalindrome
{
    public class Solution
    {
        public int LongestPalindrome(string s)
        {
            int[]count = new int[128];
            foreach (char c in s)
            {
                count[c]++;
            }
            int odd = 0;

            foreach (char c in count)
            {
                odd += c / 2 * 2;
                if (odd % 2 == 0 && c % 2 == 1)
                {
                    odd++;
                }
            }
            return odd;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            string input = "abccccdd"; // Expected: 7 → "dccaccd" is a valid longest palindrome
            int result = solution.LongestPalindrome(input);

            Console.WriteLine($"Longest palindrome length that can be built from \"{input}\" is: {result}");
        }
    }
}
