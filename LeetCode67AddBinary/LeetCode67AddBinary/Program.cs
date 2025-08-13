using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode67AddBinary
{
    public class Solution
    {
        public string AddBinary(string a, string b)
        {
            StringBuilder res = new StringBuilder();
          
            int carry = 0;

            int first = a.Length - 1;
            int second = b.Length - 1;

            while(first >= 0 || second >= 0)
            {
                int sum = carry;

                if (first >= 0)
                {
                    sum += a[first--] - '0';
                }
                if (second >= 0)
                {
                    sum += b[second--] - '0';
                }

                res.Insert(0, sum % 2);
                carry = sum / 2;
            }

            if (carry > 0)
            {
                res.Insert(0, 1);
            }
            return res.ToString();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            Console.WriteLine(solution.AddBinary("11", "1"));
            Console.WriteLine(solution.AddBinary("1010", "1011"));
        }
    }
}
