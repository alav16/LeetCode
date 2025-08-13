using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode119Pascal_sTriangleII
{
    public class Solution
    {
        public IList<int> GetRow(int rowIndex)
        {
            List<int> result = new List<int> { 1 };
            if (rowIndex == 0) return result;

            for (int i = 1; i <= rowIndex; ++i)
            {
                List<int> newRow = new List<int> { 1 };

                for (int j = 1; j < i; j++)
                {
                    newRow.Add(result[j - 1] + result[j]);
                }
                newRow.Add(1);
                result = newRow;
            }
            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution s = new Solution();
            int rowIndex = 4;
            IList<int> res = s.GetRow(rowIndex);
            Console.WriteLine(string.Join(", ", res));
        }
    }
}
