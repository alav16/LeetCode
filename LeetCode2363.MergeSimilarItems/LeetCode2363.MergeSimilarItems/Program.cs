using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode2363.MergeSimilarItems
{
    public class Solution
    {
        public IList<IList<int>> MergeSimilarItems(int[][] items1, int[][] items2)
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();

            foreach (int[] item in items1)
            {
                int value = item[0];
                int weight = item[1];
                if (dic.ContainsKey(value))
                {
                    dic[value] += weight;
                }
                else
                {
                    dic[value] = weight;
                }
            }

            foreach (int[] item in items2)
            {
                int value = item[0];
                int weight = item[1];
                if (dic.ContainsKey(value))
                {
                    dic[value] += weight;
                }
                else
                {
                    dic[value] = weight;
                }
            }

            var result = dic
                .OrderBy(x => x.Key)
                .Select(x => new List<int> { x.Key, x.Value})
                .ToList<IList<int>>();

            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[][] itmes1 = new int[][]
            {
                new int[]{ 1, 1 }, 
                new int[]{ 4, 5 },
                new int[]{ 3, 8 }
            };

            int[][] items2 = new int[][]
            {
                new int[]{3, 1 },
                new int[]{1, 5 }
            };

            Solution s = new Solution();
            var res = s.MergeSimilarItems(itmes1, items2);

            foreach (var item in res)
            {
                Console.WriteLine($"{item[0]},{item[1]}");
            }
        }
    }
}
