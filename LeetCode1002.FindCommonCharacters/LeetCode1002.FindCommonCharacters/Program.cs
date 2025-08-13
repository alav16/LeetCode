using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1002.FindCommonCharacters
{
    public class Solution
    {
        public IList<string> CommonChars(string[] words)
        {
            List<string> result = new List<string>();
            int[] arr = new int[26];

            string first = words[0];

            for (int i = 0; i < first.Length; i++)
            {
                arr[first[i] - 'a']++;
            }

            int n = words.Length;

            for (int i = 1; i < n; i++)
            {
                string current = words[i];
                int[] freq = new int[26];
                for(int j = 0; j < current.Length; ++j)
                {
                    freq[current[j] - 'a']++;
                }

                for (int j = 0; j < 26; ++j)
                {
                    arr[j] = Math.Min(arr[j], freq[j]);
                }
            }

            for (int i = 0; i < 26; ++i)
            {
                while (arr[i]-- > 0)
                {
                    result.Add(((char)(i + 'a')).ToString());
                }
            }
            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            string[] words1 = { "bella", "label", "roller" };
            IList<string> result1 = solution.CommonChars(words1);
            Console.WriteLine("Արդյունք 1: [" + string.Join(", ", result1) + "]"); // Սպասվող արդյունք: [e, l, l]

            string[] words2 = { "cool", "lock", "cook" };
            IList<string> result2 = solution.CommonChars(words2);
            Console.WriteLine("Արդյունք 2: [" + string.Join(", ", result2) + "]");
        }
    }
}
