using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode394.DecodeString
{
    public class Solution
    {
        public string DecodeString(string s)
        {
            int curr = 0;
            Stack<int> stack = new Stack<int>();
            Stack<string> strstack = new Stack<string>();
            string curText = "";

            for(int i = 0; i < s.Length; i++)
            {
                if (char.IsDigit(s[i]))
                {
                    curr = curr * 10 + s[i] - '0';
                }

                else if (s[i] == '[')
                {
                    stack.Push(curr);
                    strstack.Push(curText);
                    curr = 0;
                    curText = "";
                }
                else if (s[i] == ']')
                {
                    int count = stack.Pop();
                    string prev = strstack.Pop();
                    string repeat = "";

                    for (int j = 0; j < count; j++)
                    {
                        repeat += curText;
                    }
                    curText = prev + repeat;
                }
                else
                {
                    curText += s[i];
                }
            }
            return curText;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            string[] tests = {
                "3[a]2[bc]",      // Expected: "aaabcbc"
                "3[a2[c]]",       // Expected: "accaccacc"
                "2[abc]3[cd]ef",  // Expected: "abcabccdcdcdef"
                "abc",             // Expected: "abc"
                ""                 // Expected: ""
            };

            foreach (var test in tests)
            {
                Console.WriteLine($"Input: {test} => Output: {sol.DecodeString(test)}");
            }
        }
    }
}
