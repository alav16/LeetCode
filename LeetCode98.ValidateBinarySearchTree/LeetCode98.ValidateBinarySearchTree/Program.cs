using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode98.ValidateBinarySearchTree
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
        public bool IsValidBST(TreeNode root)
        {
            if (root == null) return true;

            List<int> res = new List<int>();

            Inorder(root, res);

            int prev = res[0];
            for (int i = 1; i < res.Count; i++)
            {
                if (res[i] <= prev)return false;
                prev = res[i];
            }
            return true;
        }

        private void Inorder(TreeNode node, List<int> res)
        {
            if (node == null) return;

            Inorder(node.left, res);
            res.Add(node.val);
            Inorder(node.right, res);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկում 1: Վավեր BST [2,1,3]
            TreeNode root1 = new TreeNode(2);
            root1.left = new TreeNode(1);
            root1.right = new TreeNode(3);

            bool result1 = solution.IsValidBST(root1);
            Console.WriteLine("Փորձարկում 1 (վավեր BST [2,1,3]): " + result1); // true

            // Փորձարկում 2: Ոչ վավեր BST [5,1,4,null,null,3,6]
            TreeNode root2 = new TreeNode(5);
            root2.left = new TreeNode(1);
            root2.right = new TreeNode(4);
            root2.right.left = new TreeNode(3);
            root2.right.right = new TreeNode(6);

            bool result2 = solution.IsValidBST(root2);
            Console.WriteLine("Փորձարկում 2 (ոչ վավեր BST [5,1,4,null,null,3,6]): " + result2); // false
        }
    }
}
