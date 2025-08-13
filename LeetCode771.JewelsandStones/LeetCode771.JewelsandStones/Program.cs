using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode771.JewelsandStones
{
    public class Solution
    {
        public int NumJewelsInStones(string jewels, string stones)
        {
            HashSet<char> jew = new HashSet<char>(jewels);

            int count = 0;

            foreach (char st in stones)
            {
                if (jew.Contains(st))
                {
                    count++;
                }
            }
            return count;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string jew = "Aa";
            string st = "jbjjhgabnAjaA";
            Solution s = new Solution();
            int res = s.NumJewelsInStones(jew, st);
            Console.WriteLine(res);
        }
    }
}
