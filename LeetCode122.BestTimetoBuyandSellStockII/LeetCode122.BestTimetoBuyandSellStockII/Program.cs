using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode122.BestTimetoBuyandSellStockII
{
    public class Solution
    {
        public int MaxProfit(int[] prices)
        {
            int profit = 0;
            for (int i = 0; i < prices.Length - 1; i++)
            {
                if (prices[i]  <  prices[i + 1])
                {
                    int dif = prices[i + 1] - prices[i];
                    profit += dif;
                }
            }
            return profit;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 7, 1, 5, 3, 6, 4 };
            Solution solution = new Solution();
            int res = solution.MaxProfit(nums);
            Console.WriteLine(res);
        }
    }
}
