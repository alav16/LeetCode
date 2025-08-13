using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode450.DeleteNodeinaBST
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
        public TreeNode DeleteNode(TreeNode root, int key)
        {
            if (root == null) return null;

            if (key < root.val)
            {
                root.left = DeleteNode(root.left, key);
            }
            else if (key > root.val)
            {
                root.right = DeleteNode(root.right, key);
            }
            else
            {
                if (root.left == null && root.right == null) return null;
                if (root.left == null) return root.right;
                if (root.right == null) return root.left;

                TreeNode next = root.right;
                while (next.left != null)
                {
                    next = next.left;
                }

                root.val = next.val;

                root.right = DeleteNode(root.right, next.val);
            }
            return root;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(5);
            root.left = new TreeNode(3);
            root.right = new TreeNode(6);
            root.left.left = new TreeNode(2);
            root.left.right = new TreeNode(4);
            root.right.right = new TreeNode(7);

            Console.WriteLine("Original tree (in-order):");
            PrintInOrder(root);
            Console.WriteLine();

            Solution solution = new Solution();
            int key = 3; // Նկուղային արժեքը, որը ուզում ես ջնջել

            root = solution.DeleteNode(root, key);

            Console.WriteLine($"\nTree after deleting {key} (in-order):");
            PrintInOrder(root);
            Console.WriteLine();
        }
        static void PrintInOrder(TreeNode node)
        {
            if (node == null) return;
            PrintInOrder(node.left);
            Console.Write(node.val + " ");
            PrintInOrder(node.right);
        }
    }
}
