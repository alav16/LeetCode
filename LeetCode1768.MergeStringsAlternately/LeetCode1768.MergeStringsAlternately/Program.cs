using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1768.MergeStringsAlternately
{
    public class Solution
    {
        public string MergeAlternately(string word1, string word2)
        {
            int i = 0;
            int j = 0;
            List<char> list = new List<char>();

            while (i < word1.Length && j < word2.Length)
            {
                list.Add(word1[i++]);
                list.Add(word2[j++]);
            }

            while (i < word1.Length)
            {
                list.Add(word1[i++]);
            }

            while (j < word2.Length)
            {
                list.Add(word2[j++]);
            }

            return string.Join(" ", list);    
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string word1 = "abc";
            string word2 = "pqr";
            Solution s = new Solution();
            string res = s.MergeAlternately(word1, word2);
            Console.WriteLine(res);
        }
    }
}
