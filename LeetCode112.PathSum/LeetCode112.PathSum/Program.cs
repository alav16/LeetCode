using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode112.PathSum
{
    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }
    public class Solution
    {
        public bool HasPathSum(TreeNode root, int targetSum)
        {
            return DFS(root, 0, targetSum);
        }

        public bool DFS(TreeNode node, int cur, int targetSum)
        {
            if (node == null) return false;

            cur += node.val;

            if (node.left == null && node.right == null && cur == targetSum) return true;

            return DFS(node.left, cur, targetSum) || DFS(node.right, cur, targetSum);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(5);
            root.left = new TreeNode(4);
            root.right = new TreeNode(8);
            root.left.left = new TreeNode(11);
            root.left.left.left = new TreeNode(7);
            root.left.left.right = new TreeNode(2);
            root.right.left = new TreeNode(13);
            root.right.right = new TreeNode(4);
            root.right.right.right = new TreeNode(1);

            Solution solution = new Solution();

            // Փորձարկել targetSum = 22
            Console.WriteLine("Փորձարկում targetSum = 22:");
            bool result1 = solution.HasPathSum(root, 22);
            Console.ForegroundColor = result1 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"Արդյունք: {result1}");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
