using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode118Pascal_sTriangle
{
    public class Solution
    {
        public IList<IList<int>> Generate(int numRows)
        {
            List<IList<int>> res = new List<IList<int>>();
            if (numRows == 0) return res;

         
            List<int> firstRow = new List<int> { 1 };
            res.Add(firstRow);

            for (int i = 1; i < numRows; i++)
            {
                List<int> prevRow = (List<int>)res[i - 1];
                List<int> newRow = new List<int> { 1 };

                for (int j = 1; j < i; j++)
                {
                    newRow.Add(prevRow[j - 1] + prevRow[j]);
                }

                newRow.Add(1);
                res.Add(newRow);
            }

            return res;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            int numRows = 15;
            var result = solution.Generate(numRows);

            foreach (var row in result)
            {
                Console.WriteLine("[" + string.Join(", ", row) + "]");
            }
        }
    }
}