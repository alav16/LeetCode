using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode680.ValidPalindromeII
{
    public class Solution
    {
        public bool ValidPalindrome(string s)
        {
            if (s == null)return false;

            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                if (s[left] != s[right])
                {
                    return IsPalindrome(s, left + 1, right) || IsPalindrome(s,left, right - 1);
                }
                left++;
                right--;
            }
            return true;
        }
        private bool IsPalindrome(string s, int left, int right)
        {
            while (left < right)
            {
                if (s[left] != s[right])
                {
                    return false;
                }
                left++;
                right--;
            }
            return true;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            string[] testCases = { "aba", "abca", "abc", "deeee", "racecar", "abcdba" };

            foreach (var s in testCases)
            {
                bool result = solution.ValidPalindrome(s);
                Console.WriteLine($"Is \"{s}\" a valid palindrome (with at most one deletion)? {result}");
            }
        }
    }
}
