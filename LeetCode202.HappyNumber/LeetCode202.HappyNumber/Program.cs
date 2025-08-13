using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode202.HappyNumber
{
    public class Solution
    {
        public bool IsHappy(int n)
        {
            if (n < 0) return false;

            HashSet<int> seen = new HashSet<int>();

            while (n != 1)
            {
                int sum = 0;
                while(n > 0){
                    int dig = n % 10;
                    sum += dig * dig;
                    n = n / 10;
                }

                if (seen.Contains(sum))
                {
                    return false;
                }
                
                seen.Add(sum);

                n = sum;

            }
            return true;
        }
    }
    internal class Program
    {

        static void Main(string[] args)
        {
            Solution sol = new Solution();

            int[] testNumbers = { 19, 2, 7, 20, 1 };
            foreach (int n in testNumbers)
            {
                Console.WriteLine($"Is {n} a happy number? {sol.IsHappy(n)}");
            }
        }
    }
}
