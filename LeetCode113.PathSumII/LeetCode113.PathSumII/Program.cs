using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode113.PathSumII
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
        public IList<IList<int>> PathSum(TreeNode root, int targetSum)
        {
            List<IList<int>> res = new List<IList<int>>();
            Stack<int> path = new Stack<int>();
            FindPathSum(root, targetSum, res, path, 0);
            return res;
        }
        public void FindPathSum(TreeNode node, int targetSum, List<IList<int>> res, Stack<int> path, int cur)
        {
            if (node == null) return;

            path.Push(node.val);
            cur += node.val;

            if (node.left == null && node.right == null && cur == targetSum)
            {
                res.Add(path.Reverse().ToList());
            }

            FindPathSum(node.left, targetSum, res, path, cur);
            FindPathSum(node.right, targetSum, res, path, cur);
            path.Pop();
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
            root.right.right.left = new TreeNode(5);
            root.right.right.right = new TreeNode(1);

            Solution solution = new Solution();

            // Փորձարկել targetSum = 22
            Console.WriteLine("Փորձարկում targetSum = 22:");
            var result = solution.PathSum(root, 22);
            Console.ForegroundColor = result.Any() ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"Գտնված ճանապարհներ: [{string.Join(", ", result.Select(p => $"[{string.Join(", ", p)}]"))}]");
            Console.ResetColor();
            Console.WriteLine();

        }
    }
}
