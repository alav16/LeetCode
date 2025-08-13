using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode744.FindSmallestLetterGreaterThanTarget
{
    public class Solution
    {
        public char NextGreatestLetter(char[] letters, char target)
        {
            int left = 0;
            int right = letters.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (letters[mid] <= target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return left < letters.Length ? letters[left] : letters[0];
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            char[] letters1 = { 'c', 'f', 'j' };
            char target1 = 'a';
            char result1 = solution.NextGreatestLetter(letters1, target1);
            Console.WriteLine($"letters = ['c', 'f', 'j'], target = 'a' → Result: {result1}"); // Սպասվում է: 'c'

            // Թեստային դեպք 2
            char[] letters2 = { 'c', 'f', 'j' };
            char target2 = 'c';
            char result2 = solution.NextGreatestLetter(letters2, target2);
            Console.WriteLine($"letters = ['c', 'f', 'j'], target = 'c' → Result: {result2}"); // Սպասվում է: 'f'

            // Թեստային դեպք 3
            char[] letters3 = { 'c', 'f', 'j' };
            char target3 = 'k';
            char result3 = solution.NextGreatestLetter(letters3, target3);
            Console.WriteLine($"letters = ['c', 'f', 'j'], target = 'k' → Result: {result3}"); // Սպասվում է: 'c
        }
    }
}
