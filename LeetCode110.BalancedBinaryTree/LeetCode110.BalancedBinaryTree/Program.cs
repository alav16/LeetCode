using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode110.BalancedBinaryTree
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
        public bool IsBalanced(TreeNode root)
        {
            if (root == null) return true;

            int leftHeight = GetHeight(root.left);
            int rightHeight = GetHeight(root.right);

            bool left = IsBalanced(root.left);
            bool right = IsBalanced(root.right);

            return Math.Abs(leftHeight - rightHeight) <= 1 && left && right;
        }

        private int GetHeight(TreeNode node)
        {
            if (node == null) return 0;

            return 1 + Math.Max(GetHeight(node.left), GetHeight(node.right));
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկում 1: LeetCode օրինակ [3,9,20,null,null,15,7] (հավասարակշռված)
            TreeNode root1 = new TreeNode(3);
            root1.left = new TreeNode(9);
            root1.right = new TreeNode(20);
            root1.right.left = new TreeNode(15);
            root1.right.right = new TreeNode(7);
            Console.WriteLine("Փորձարկում 1: [3,9,20,null,null,15,7]");
            Console.WriteLine("  Հավասարակշռված: " + solution.IsBalanced(root1)); // true
        }
    }
}
