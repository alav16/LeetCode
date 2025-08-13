using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode124.BinaryTreeMaximumPathSum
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
        int maxSum = int.MinValue;
        public int MaxPathSum(TreeNode root)
        {
            if (root == null) return 0;

            MaxPathSumHelper(root);
            return maxSum;

        }
        public int MaxPathSumHelper(TreeNode node)
        {
            if (node == null) return 0;
            int left = Math.Max(0, MaxPathSumHelper(node.left));
            int right = Math.Max(0, MaxPathSumHelper(node.right));

            int cur = node.val + left + right;

            maxSum = Math.Max(maxSum, cur);

            return Math.Max(node.val, Math.Max(node.val + left, node.val + right)); 
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root1 = new TreeNode(1);
            root1.left = new TreeNode(2);
            root1.right = new TreeNode(3);

            Solution solution = new Solution();

            // Փորձարկել ծառով [1,2,3]
            Console.WriteLine("Փորձարկում ծառով [1,2,3]:");
            int result1 = solution.MaxPathSum(root1);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Առավելագույն ճանապարհի գումար: {result1}");
            Console.ResetColor();
            Console.WriteLine();

            // Ստեղծել մեկ այլ ծառ [-10,9,20,null,null,15,7]
            TreeNode root2 = new TreeNode(-10);
            root2.left = new TreeNode(9);
            root2.right = new TreeNode(20);
            root2.right.left = new TreeNode(15);
            root2.right.right = new TreeNode(7);

            // Փորձարկել ծառով [-10,9,20,null,null,15,7]
            Console.WriteLine("Փորձարկում ծառով [-10,9,20,null,null,15,7]:");
            int result2 = solution.MaxPathSum(root2);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Առավելագույն ճանապարհի գումար: {result2}");
            Console.ResetColor();

        }
    }
}
