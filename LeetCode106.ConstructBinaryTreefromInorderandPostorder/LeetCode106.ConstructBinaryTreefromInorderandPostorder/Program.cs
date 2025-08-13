using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode106.ConstructBinaryTreefromInorderandPostorder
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
        public TreeNode BuildTree(int[] inorder, int[] postorder)
        {
            if (postorder == null || inorder == null || postorder.Length != inorder.Length || inorder.Length == 0) return null;

            Dictionary<int, int> dic = new Dictionary<int, int>();
            for (int i = 0; i < inorder.Length; i++)
            {
                dic.Add(inorder[i], i);
            }
            return Split(postorder, dic, postorder.Length - 1, 0, inorder.Length - 1);
        }
        private TreeNode Split(int[] postorder, Dictionary<int, int> dic, int rootIndex, int left, int right)
        {
            if (left > right) return null;
            
            TreeNode root = new TreeNode(postorder[rootIndex]);
            int mid = dic[postorder[rootIndex]];

            if (mid < right)
            {
                root.right = Split(postorder, dic, rootIndex - 1, mid + 1, right);
            }

            if (mid > left)
            {
                root.left = Split(postorder, dic, rootIndex - (right - mid) - 1, left, mid - 1);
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

        private static void PrintPostorder(TreeNode node, List<int> result)
        {
            if (node == null) return;
            PrintPostorder(node.left, result);
            PrintPostorder(node.right, result);
            result.Add(node.val);
        }
        static void Main(string[] args)
        {

            Solution solution = new Solution();
            List<int> inorderResult = new List<int>();
            List<int> postorderResult = new List<int>();

            // Փորձարկում 1: LeetCode օրինակ
            int[] inorder1 = { 9, 3, 15, 20, 7 };
            int[] postorder1 = { 9, 15, 7, 20, 3 };
            TreeNode root1 = solution.BuildTree(inorder1, postorder1);
            inorderResult.Clear();
            postorderResult.Clear();
            PrintInorder(root1, inorderResult);
            PrintPostorder(root1, postorderResult);
            Console.WriteLine("Փորձարկում 1:");
            Console.WriteLine("  Inorder: " + string.Join(",", inorderResult)); // [9,3,15,20,7]
            Console.WriteLine("  Postorder: " + string.Join(",", postorderResult)); // [9,15,7,20,3]
        }
    }
}
