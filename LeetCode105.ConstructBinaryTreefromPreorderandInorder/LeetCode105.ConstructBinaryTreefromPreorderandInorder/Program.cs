using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode105.ConstructBinaryTreefromPreorderandInorder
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
        public TreeNode BuildTree(int[] preorder, int[] inorder)
        {
            if (preorder == null || inorder == null || preorder.Length != inorder.Length) return null;
            Dictionary<int, int> dic = new Dictionary<int, int>();
            for (int i = 0; i < inorder.Length; i++)
            {
                dic.Add(inorder[i], i);
            }
            return Split(preorder, dic, 0, 0, inorder.Length - 1);
        }

        private TreeNode Split(int[] preorder, Dictionary<int, int> dic, int rootindex, int left, int right)
        {
            if (left > right) return null;
            TreeNode root = new TreeNode(preorder[rootindex]);

            int mid = dic[preorder[rootindex]];
            if (mid > left)
            {
                root.left = Split(preorder, dic, rootindex + 1, left, mid - 1);
            }
            if (mid < right)
            {
                root.right = Split(preorder, dic, rootindex + mid - left + 1, mid + 1, right);
            }

            return root; 
        }
    }
    internal class Program
    {
        private static void PrintInorder(TreeNode node, List<int> result)
        {
            if (node == null) return;
            PrintInorder(node.left, result);
            result.Add(node.val);
            PrintInorder(node.right, result);
        }

        private static void PrintPreorder(TreeNode node, List<int> result)
        {
            if (node == null) return;
            result.Add(node.val);
            PrintPreorder(node.left, result);
            PrintPreorder(node.right, result);
        }

        static void Main(string[] args)
        {
            Solution solution = new Solution();
            List<int> inorderResult = new List<int>();
            List<int> preorderResult = new List<int>();

            // Փորձարկում 1: LeetCode օրինակ [3,9,20,15,7], inorder: [9,3,15,20,7]
            int[] preorder1 = { 3, 9, 20, 15, 7 };
            int[] inorder1 = { 9, 3, 15, 20, 7 };
            TreeNode root1 = solution.BuildTree(preorder1, inorder1);
            inorderResult.Clear();
            preorderResult.Clear();
            PrintInorder(root1, inorderResult);
            PrintPreorder(root1, preorderResult);
           
            Console.WriteLine("  Inorder: " + string.Join(",", inorderResult)); // [9,3,15,20,7]
            Console.WriteLine("  Preorder: " + string.Join(",", preorderResult)); // [3,9,20,15,7]

        
        }
    }
}
