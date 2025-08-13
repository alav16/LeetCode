using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode240.Searcha2DMatrixII
{
    public class Solution
    {
        public bool SearchMatrix(int[][] matrix, int target)
        {
            int m = matrix[0].Length;
            int n = matrix.Length;

            int row = 0;
            int column = m - 1;
            

            while (row < n && column >= 0)
            {
                if (matrix[row][column] == target)
                {
                    return true;
                }
                else if (matrix[row][column] < target)
                {
                    row++;
                }
                else
                {
                    column--;
                }
            }
            return false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[][] matrix = new int[][]
            {
                new int[]{1, 4, 7, 11, 15},
                new int[]{2, 5, 8, 12, 19},
                new int[]{3, 6, 9, 16, 22},
                new int[]{10, 13, 14, 17, 24},
                new int[]{18, 21, 23, 26, 30}
            };

            int target = 14;
            Solution s = new Solution();
            bool res = s.SearchMatrix(matrix, target);
            Console.WriteLine(res);
        }
    }
}
