using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode875.KokoEatingBananas
{
    public class Solution
    {
        public int MinEatingSpeed(int[] piles, int h)
        {
            int minSpeed = 1;
            int maxSpeed = piles.Max();

            while (minSpeed < maxSpeed)
            {
                int mid = minSpeed + (maxSpeed - minSpeed) / 2;

                if (CanEat(piles, h, mid))
                {
                    maxSpeed = mid;
                }
                else
                {
                    minSpeed = mid + 1;
                }
            }

            return minSpeed;
        }

        private bool CanEat(int[] piles, int h, int speed)
        {
            int hours = 0;

            foreach (int i in piles)
            {
                hours += (i + speed - 1) / speed;
            }
            return hours <= h;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] piles = { 3, 6, 7, 11 };
            int h = 8;

            Solution sol = new Solution();
            int result = sol.MinEatingSpeed(piles, h);

            Console.WriteLine($"Minimum eating speed: {result}");
        }
    }
}
