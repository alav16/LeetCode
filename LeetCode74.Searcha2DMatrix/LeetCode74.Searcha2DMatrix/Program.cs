using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode74.Searcha2DMatrix
{
    public class Solution
    {
        public bool SearchMatrix(int[][] matrix, int target)
        {
            int row = matrix.Length;
            int column = matrix[0].Length;
            int top = 0;
            int bottom = row - 1;
            int selectRow = -1;

            while (top <= bottom)
            {
                int mid = top + (bottom - top) / 2;
                if (target >= matrix[mid][0] && target <= matrix[mid][column - 1])
                {
                    selectRow = mid;
                    break;
                }
    
                else if (target < matrix[mid][0])
                {
                    bottom = mid - 1;
                }
                else
                {
                    top = mid + 1;
                }
            }

            if (selectRow == -1)
            {
                return false;
            }

            int left = 0;
            int right = column - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (matrix[selectRow][mid] == target)
                {
                    return true;
                }
                else if (matrix[selectRow][mid] < target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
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
                new int[]{ 1, 3, 5, 7 }, 
                new int[]{ 10, 11, 16, 20 },
                new int[]{ 23, 30, 34, 60 } 
            };
            Solution solution = new Solution();
            int target = 3;
            bool res = solution.SearchMatrix(matrix, target);
            Console.WriteLine(res);
        }
    }
}
