using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode227.BasicCalculatorII
{
    public class Solution
    {
        public int Calculate(string s)
        {
            if (s == null || s.Length == 0) return 0;

            Stack<int> stack = new Stack<int>();

            int curr = 0;
            char op = '+';
            
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsDigit(s[i]))
                {
                    curr = curr  * 10 + s[i] - '0';
                }

                if (!char.IsDigit(s[i]) && s[i] != ' ' || i == s.Length - 1)
                {
                    if (op == '+')
                    {
                        stack.Push(curr);
                    }
                    else if (op == '-')
                    {
                        stack.Push(-curr);
                    }
                    else if (op == '*')
                    {
                        stack.Push(stack.Pop() * curr);
                    }
                    else if (op == '/')
                    {
                        stack.Push(stack.Pop() / curr);
                    }
                    op = s[i];
                    curr = 0;
                }
            }
            int sum = 0;
            while(stack.Count > 0)
            {
                sum += stack.Pop();
            }
            return sum;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            string expr1 = "3+2*2";
            Console.WriteLine($"Input: {expr1} => Output: {sol.Calculate(expr1)}"); // Expected: 7

            string expr2 = " 3/2 ";
            Console.WriteLine($"Input: {expr2} => Output: {sol.Calculate(expr2)}"); // Expected: 1

            string expr3 = " 3+5 / 2 ";
            Console.WriteLine($"Input: {expr3} => Output: {sol.Calculate(expr3)}"); // Expected: 5

            string expr4 = "14-3/2";
            Console.WriteLine($"Input: {expr4} => Output: {sol.Calculate(expr4)}"); // Expected: 13
        }
    }
}
