using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode226.InvertBinaryTree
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
        public TreeNode InvertTree(TreeNode root)
        {
            if (root == null) return null;
            TreeNode tmp = root.left;
            root.left = root.right;
            root.right = tmp;

            InvertTree(root.left);
            InvertTree(root.right);
            return root;
        }
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(4);
            root.left = new TreeNode(2, new TreeNode(1), new TreeNode(3));
            root.right = new TreeNode(7, new TreeNode(6), new TreeNode(9));

            Console.WriteLine("Original tree (pre-order):");
            PrintPreOrder(root);
            Console.WriteLine();

            Solution solution = new Solution();
            TreeNode inverted = solution.InvertTree(root);

            Console.WriteLine("Inverted tree (pre-order):");
            PrintPreOrder(inverted);
        }
        static void PrintPreOrder(TreeNode node)
        {
            if (node == null) return;
            Console.Write(node.val + " ");
            PrintPreOrder(node.left);
            PrintPreOrder(node.right);
        }
    }
}
