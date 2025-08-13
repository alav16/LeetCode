using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode242.ValidAnagram
{
    public class Solution
    {
        public bool IsAnagram(string s, string t)
        {
            int[] arr = new int[26];

            for (int i = 0; i < s.Length; i++)
            {
                arr[s[i] - 'a']++;
            }

            int[] arr1 = new int[26];

            for (int i = 0; i < t.Length; i++)
            {
                arr1[t[i] - 'a']++;
            }

            for (int i = 0; i < 26; ++i)
            {
                if (arr[i] != arr1[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            var testCases = new List<(string s, string t, bool expected)> {
            ("anagram", "nagaram", true),  // Անագրամ
            ("rat", "car", false),        // Ոչ անագրամ
            ("", "", true),               // Դատարկ տողեր
            ("a", "b", false),           // Տարբեր նիշեր
            ("ab", "ba", true)           // Անագրամ
        };

            foreach (var test in testCases)
            {
                bool result = solution.IsAnagram(test.s, test.t);
                Console.WriteLine($"s: \"{test.s}\", t: \"{test.t}\", Արդյունք: {result}, Ակնկալվող: {test.expected}");
            }
        }
    }
}
