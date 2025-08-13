using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode617.MergeTwoBinaryTrees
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
        public TreeNode MergeTrees(TreeNode root1, TreeNode root2)
        {
            if (root1 == null && root2 == null) return null;
            if (root1 == null) return root2;
            if (root2 == null) return root1;

            TreeNode root = new TreeNode(root1.val + root2.val);

            root.left = MergeTrees(root1.left, root2.left);
            root.right = MergeTrees(root1.right, root2.right);
            return root;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root1 = new TreeNode(1);
            root1.left = new TreeNode(3, new TreeNode(5), null);
            root1.right = new TreeNode(2);

            // Երկրորդ ծառ
            TreeNode root2 = new TreeNode(2);
            root2.left = new TreeNode(1, null, new TreeNode(4));
            root2.right = new TreeNode(3, null, new TreeNode(7));

            Solution solution = new Solution();
            TreeNode merged = solution.MergeTrees(root1, root2);

            Console.WriteLine("Merged Tree (Pre-order):");
            PrintPreOrder(merged);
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
