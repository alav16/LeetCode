using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode344.ReverseString
{
    public class Solution
    {
        public void ReverseString(char[] s)
        {
            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                (s[left], s[right]) = (s[right], s[left]);
                left++;
                right--;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();

            char[] s1 = { 'h', 'e', 'l', 'l', 'o' };
            sol.ReverseString(s1);
            Console.WriteLine("Result 1: " + new string(s1)); // Expected: "olleh"

            char[] s2 = { 'A', 'r', 'm', 'e', 'n', 'i', 'a' };
            sol.ReverseString(s2);
            Console.WriteLine("Result 2: " + new string(s2)); // Expected: "ainemrA"

            char[] s3 = { 'a' };
            sol.ReverseString(s3);
            Console.WriteLine("Result 3: " + new string(s3)); // Expected: "a"

        }
    }
}
