using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode387.FirstUniqueCharacterinaString
{
    public class Solution
    {
        public int FirstUniqChar(string s)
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

            for (int i = 0; i < s.Length; i++)
            {
                if (dic[s[i]] == 1)
                {
                    return i;
                }
            }
            return -1;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկման օրինակներ
            var testCases = new List<(string s, int expected)> {
            ("leetcode", 0),      // 'l' (ինդեքս 0) առաջին եզակի նիշն է
            ("loveleetcode", 2),  // 'v' (ինդեքս 2) առաջին եզակի նիշն է
            ("aabb", -1),         // Ոչ մի եզակի նիշ
            ("", -1),             // Դատարկ տող
            ("z", 0)              // 'z' (ինդեքս 0) միակ նիշն է
        };

            foreach (var test in testCases)
            {
                int result = solution.FirstUniqChar(test.s);
                Console.WriteLine($"s: \"{test.s}\", Արդյունք: {result}, Ակնկալվող: {test.expected}");
            }
        }
    }
}
