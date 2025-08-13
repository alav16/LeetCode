using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode121.BestTimetoBuyandSellStock
{
    public class Solution
    {
        public int MaxProfit(int[] prices)
        {
            int maxProfit = 0;
            int minPrice = prices[0];

            for (int i = 1; i < prices.Length; i++)
            {
                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                }
                else
                {
                    int cur = prices[i] - minPrice;
                    if (cur > maxProfit)
                    {
                        maxProfit = cur;
                    }
                }
            }
            return maxProfit;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 7, 1, 5, 3, 6, 4 };
            Solution s = new Solution();
            int res = s.MaxProfit(arr);
            Console.WriteLine(res);
        }
    }
}
