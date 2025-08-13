using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode108.ConvertSortedArraytoBinarySearchTree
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
        public TreeNode SortedArrayToBST(int[] nums)
        {
            if (nums.Length < 0)return null;

            return GetBST(nums, 0, nums.Length - 1);
        }

        private TreeNode GetBST(int[] nums, int left, int right)
        {
            if (left > right) return null;

            int mid = (left + right) / 2;
            TreeNode root = new TreeNode(nums[mid]);

            root.left = GetBST(nums, left, mid - 1);
            root.right = GetBST(nums, mid + 1, right);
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
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            List<int> inorderResult = new List<int>();

            // Փորձարկում 1: LeetCode օրինակ [-10,-3,0,5,9]
            int[] nums1 = { -10, -3, 0, 5, 9 };
            TreeNode root1 = solution.SortedArrayToBST(nums1);
            inorderResult.Clear();
            PrintInorder(root1, inorderResult);
            Console.WriteLine("  Inorder: " + string.Join(",", inorderResult)); // [-10,-3,0,5,9]
            // Սպասվող ծառ (օրինակ):
            //       0
            //      / \
            //    -3   9
            //    /   /
            //  -10  5
        }
    }
}
