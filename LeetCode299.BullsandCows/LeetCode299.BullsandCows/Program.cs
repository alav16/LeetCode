using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode299.BullsandCows
{
    public class Solution
    {
        public string GetHint(string secret, string guess)
        {
            int bulls = 0;
            int cows = 0;

            int[] secretFreq = new int[10];
            int[] guessFreq = new int[10];

            for (int i = 0; i < secret.Length; i++)
            {
                char secretChar = secret.ToCharArray()[i];

                char guessChar = guess.ToCharArray()[i];

                if (secretChar == guessChar)
                {
                    bulls++;
                }
                else
                {
                    secretFreq[secretChar - '0']++;
                    guessFreq[guessChar - '0']++;
                } 
            }
            for (int i = 0; i < 10; ++i)
            {
                cows += Math.Min(secretFreq[i], guessFreq[i]);
            }
            return bulls + "A" + cows + "B";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            string secret = "1807";
            string guess = "7810";

            string result = solution.GetHint(secret, guess);
            Console.WriteLine($"Secret: {secret}");
            Console.WriteLine($"Guess : {guess}");
            Console.WriteLine("Hint  : " + result);

            // Ավելացնենք ևս մեկ օրինակ
            string secret2 = "1123";
            string guess2 = "0111";
            string result2 = solution.GetHint(secret2, guess2);
            Console.WriteLine();
            Console.WriteLine($"Secret: {secret2}");
            Console.WriteLine($"Guess : {guess2}");
            Console.WriteLine("Hint  : " + result2);
        }
    }
}
