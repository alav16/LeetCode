using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode374.GuessNumberHigherorLower
{
    public class GuessGame
    {
        private int pickedNumber;
        public GuessGame(int picked)
        {
            pickedNumber = picked;
        }
        protected int guess(int num)
        {
            if (num > pickedNumber) return -1;
            if (num < pickedNumber) return 1;
            return 0;
        }
    }
    public class Solution : GuessGame
    {
        public Solution(int picked) : base(picked) { }
        public int GuessNumber(int n)
        {
            int left = 1;
            int right = n;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int res = guess(mid);
                if (res == 0)
                {
                    return mid;
                }
                else if (res == 1)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return left;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution1 = new Solution(6);
            int result1 = solution1.GuessNumber(10);
            Console.WriteLine($"n = 10, picked = 6, Result: {result1}"); // Սպասվում է: 6

            // Թեստային դեպք 2: n = 1, թաքնված թիվ = 1
            Solution solution2 = new Solution(1);
            int result2 = solution2.GuessNumber(1);
            Console.WriteLine($"n = 1, picked = 1, Result: {result2}"); // Սպասվում է: 1

            // Թեստային դեպք 3: n = 2, թաքնված թիվ = 2
            Solution solution3 = new Solution(2);
            int result3 = solution3.GuessNumber(2);
            Console.WriteLine($"n = 2, picked = 2, Result: {result3}"); // Սպասվում է: 2
        }
    }
}
