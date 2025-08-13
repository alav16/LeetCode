using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode543.DiameterofBinaryTree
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
        int maxDiameter = 0;
        public int DiameterOfBinaryTree(TreeNode root)
        {
            if (root == null) return 0;

            DFS(root);
            return maxDiameter;
        }

        public int DFS(TreeNode node)
        {
            if (node == null) return 0;
            int left = DFS(node.left);
            int right = DFS(node.right);

            maxDiameter = Math.Max(maxDiameter, left + right) ;
            return Math.Max(left,right) + 1;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2);
            root.right = new TreeNode(3);
            root.left.left = new TreeNode(4);
            root.left.right = new TreeNode(5);

            Solution solution = new Solution();
            int diameter = solution.DiameterOfBinaryTree(root);

            Console.WriteLine($"Տրամագիծը (Diameter): {diameter}"); // Պետք է լինի 3
        }
    }
}
