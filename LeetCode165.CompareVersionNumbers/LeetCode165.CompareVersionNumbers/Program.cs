using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode165.CompareVersionNumbers
{
    public class Solution
    {
        public int CompareVersion(string version1, string version2)
        {
            int i = 0;
            int j = 0;
            int len1 = version1.Length;
            int len2 = version2.Length;
            int curr1 = 0;
            int curr2 = 0;

            while (i < len1 || j < len2)
            {
                curr1 = 0;
                curr2 = 0;
                while (i < len1 && version1[i] != '.')
                {
                    curr1 = curr1 * 10 + version1[i] - '0';
                    i++;
                }
                while (j < len2 && version2[j] != '.')
                {
                    curr2 = curr2 * 10 + version2[j] - '0';
                    j++;
                }

                if (curr1 < curr2) return -1;
                else if (curr1 > curr2) return 1;
                i++;
                j++;
            }
            return 0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            string version1 = "1.01";
            string version2 = "1.001";

            int result = solution.CompareVersion(version1, version2);
            Console.WriteLine($"CompareVersion(\"{version1}\", \"{version2}\") = {result}");
        }
    }
}
