using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode20.ValidParentheses
{
    public class Solution
    {
        public bool IsValid(string s)
        {
            Stack<char> stack = new Stack<char>();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(' || s[i] == '[' || s[i] == '{')
                {
                    stack.Push(s[i]);
                }
                else if (s[i] == ')' || s[i] == ']' || s[i] == '}')
                {
                    char top = stack.Pop();
                    if ((s[i] == ')' && top != '(') || (s[i] == ']' && top != '[' || s[i] == '}' && top != '{')) return false;
                    
                }
            }
            return stack.Count == 0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            string s = "()[]{}";
            bool res = solution.IsValid(s);
            Console.WriteLine(res);
        }
    }
}
