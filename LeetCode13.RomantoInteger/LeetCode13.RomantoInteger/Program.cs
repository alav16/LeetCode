using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode13.RomantoInteger
{
    public class Solution
    {
        public int RomanToInt(string s)
        {
            Dictionary<char, int> dic = new Dictionary<char, int>();

            dic.Add('I', 1);
            dic.Add('V', 5);
            dic.Add('X', 10);
            dic.Add('L', 50);
            dic.Add('C', 100);
            dic.Add('D', 500);
            dic.Add('M', 1000);

            int res = dic[s[s.Length - 1]];

            for (int i = s.Length - 2; i >= 0; i--)
            {
                if (dic[s[i]] < dic[s[i+ 1]])
                {
                    res -= dic[s[i]];
                }
                else
                {
                    res += dic[s[i]];
                }
            }
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string num = "LVIII";
            Solution solution = new Solution();
            int res = solution.RomanToInt(num);
            Console.WriteLine(res);
        }
    }
}
