using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode230.KthSmallestElementinaBST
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
        public int KthSmallest(TreeNode root, int k)
        {
            List<int> res = new List<int>();
            InOrder(root, res);
            return res[k - 1];
        }
    
        public void InOrder(TreeNode node, List<int> res)
        {
            if (node == null) return;
            InOrder(node.left, res);
            res.Add(node.val);
            InOrder(node.right, res);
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
            root.left.left.left = new TreeNode(1);

            Solution solution = new Solution();
            int k = 3;
            int kthSmallest = solution.KthSmallest(root, k);

            Console.WriteLine($"The {k}-th smallest element is: {kthSmallest}");
        }
    }
}
