using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode9PalindromeNumber
{
    public class Solution
    {
        public bool IsPalindrome(int x)
        {
            if (x < 0)
            {
                return false;
            }

            int num = 0;
            int y = x;

            while (x > 0)
            {
                num = num * 10 + x % 10;
                x = x / 10;
            }

            if (num == y)
            {
                return true;
            }
            return false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 121;
            Solution s = new Solution();
            bool res = s.IsPalindrome(num);
            Console.WriteLine(res);
        }
    }
}
