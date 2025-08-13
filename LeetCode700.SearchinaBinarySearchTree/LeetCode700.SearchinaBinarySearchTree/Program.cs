using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode700.SearchinaBinarySearchTree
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
        public TreeNode SearchBST(TreeNode root, int val)
        {
            if (root == null) return null;
            if (root.val == val) return root;

            if (val < root.val)
            {
                return SearchBST(root.left, val);
            }
            else
            {
                return SearchBST(root.right, val);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(4);
            root.left = new TreeNode(2);
            root.right = new TreeNode(7);
            root.left.left = new TreeNode(1);
            root.left.right = new TreeNode(3);

            Solution solution = new Solution();

            int target = 2;
            TreeNode result = solution.SearchBST(root, target);

            Console.WriteLine($"Searching for value: {target}");
            if (result != null)
            {
                Console.WriteLine($"Found node with value: {result.val}");
                Console.WriteLine("Subtree rooted at found node (Pre-order):");
                PrintPreOrder(result);
            }
            else
            {
                Console.WriteLine("Value not found in BST.");
            }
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
