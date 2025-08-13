using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1754.LargestMergeOfTwoStrings
{
    public class Solution
    {
        public string LargestMerge(string word1, string word2)
        {
            string merg = "";
            int i = 0, j = 0;

            while (i < word1.Length && j < word2.Length)
            {
                if (word1.Substring(i).CompareTo(word2.Substring(j)) >= 0)
                {
                    merg += word1[i];
                    i++;
                }
                else
                {
                    merg += word2[j];
                    j++;
                }
            }
            while (i < word1.Length)
            {
                merg += word1[i];
                i++;
            }
            while (j < word2.Length)
            {
                merg += word2[j];
                j++;
            }
            return merg;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string word1 = "cabaa";
            string word2 = "bcaaa";
            Solution solution = new Solution();
            string res = solution.LargestMerge(word1, word2);
            Console.WriteLine(res);
        }
    }
}
