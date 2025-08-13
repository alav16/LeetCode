using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode389.FindtheDifference
{
    public class Solution
    {
        public char FindTheDifference(string s, string t)
        {
            Dictionary<char, int> dic = new Dictionary<char, int>();

            for (int i = 0; i < s.Length; i++)
            {
                if (dic.ContainsKey(s[i]))
                {
                    dic[s[i]]++;
                }
                else
                {
                    dic[s[i]] = 1;
                }
            }

            for (int i = 0; i < t.Length; i++)
            {
                if (dic.ContainsKey(t[i]))
                {
                    dic[t[i]]--;
                }
                else
                {
                    return t[i];
                }
            }
            return default(char);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկման օրինակներ
            var testCases = new List<(string s, string t, char expected)> {
            ("abcd", "abcde", 'e'),
            ("", "y", 'y'),
            ("ae", "aea", 'a'),
            ("hello", "helloo", 'o')
        };

            foreach (var test in testCases)
            {
                char result = solution.FindTheDifference(test.s, test.t);
                Console.WriteLine($"s: \"{test.s}\", t: \"{test.t}\", Արդյունք: '{result}', Ակնկալվող: '{test.expected}'");
            }
        }
    }
}
