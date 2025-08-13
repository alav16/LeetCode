using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode701.InsertintoaBinarySearchTree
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
        public TreeNode InsertIntoBST(TreeNode root, int val)
        {
            if (root == null) return new TreeNode(val);

            if (val < root.val)
            {
                root.left = InsertIntoBST(root.left, val);
            }
            else
            {
                root.right = InsertIntoBST(root.right, val);
            }
            return root;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Սկսենք ծառը
            TreeNode root = new TreeNode(4);
            root.left = new TreeNode(2);
            root.right = new TreeNode(7);
            root.left.left = new TreeNode(1);
            root.left.right = new TreeNode(3);

            Console.WriteLine("Before insertion (InOrder):");
            PrintInOrder(root);
            Console.WriteLine();

            // Նոր արժեքը
            int val = 5;
            root = solution.InsertIntoBST(root, val);

            Console.WriteLine($"After inserting {val} (InOrder):");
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
