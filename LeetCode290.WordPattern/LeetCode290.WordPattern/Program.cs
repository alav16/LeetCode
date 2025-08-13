using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode290.WordPattern
{
    public class Solution
    {
        public bool WordPattern(string pattern, string s)
        {
            Dictionary<char, string> dic1 = new Dictionary<char, string>();
            Dictionary<string, char> dic2 = new Dictionary<string, char>();

            string[] res = s.Split(' ');

            for (int i = 0; i < pattern.Length - 1; i++)
            {
                if (!dic1.ContainsKey(pattern[i]))
                {
                    dic1.Add(pattern[i], res[i]);
                }
                else if (dic1[pattern[i]] != res[i])
                {
                    return false;
                }

                if (!dic2.ContainsKey(res[i]))
                {
                    dic2.Add(res[i], pattern[i]);
                }
                else if (dic2[res[i]] != pattern[i])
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

            var testCases = new List<(string pattern, string s, bool expected)> {
            ("abba", "dog cat cat dog", true),
            ("abba", "dog cat cat fish", false),
            ("aaaa", "dog dog dog dog", true),
            ("abba", "dog dog dog dog", false),
            ("abc", "dog cat", false)
        };

            foreach (var test in testCases)
            {
                bool result = solution.WordPattern(test.pattern, test.s);
                Console.WriteLine($"pattern: \"{test.pattern}\", s: \"{test.s}\", Արդյունք: {result}, Ակնկալվող: {test.expected}");
            }
        }
    }
}
