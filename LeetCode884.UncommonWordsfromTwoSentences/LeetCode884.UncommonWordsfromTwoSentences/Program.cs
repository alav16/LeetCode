using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode884.UncommonWordsfromTwoSentences
{
    public class Solution
    {
        public string[] UncommonFromSentences(string s1, string s2)
        {
            Dictionary<string, int> dic = new Dictionary<string, int>();

            foreach(string s in s1.Split(' '))
            {
                if (dic.ContainsKey(s))
                {
                    dic[s]++;
                }
                else
                {
                    dic[s] = 1;
                }
            }

            foreach(string word in s2.Split(' '))
            {
                if (dic.ContainsKey(word))
                {
                    dic[word]++;
                }
                else
                {
                    dic[word] = 1;
                }
            }
            List<string> res = new List<string>();

            foreach(var pair in dic)
            {
                if (pair.Value == 1)
                {
                    res.Add(pair.Key);
                }
            }
            return res.ToArray();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string s1 = "this apple is sweet";
            string s2 = "this apple is sour";

            Solution sol = new Solution();
            string[] result = sol.UncommonFromSentences(s1, s2);

            Console.WriteLine("Uncommon words:");
            foreach (string word in result)
            {
                Console.WriteLine(word);
            }
        }
    }
}
