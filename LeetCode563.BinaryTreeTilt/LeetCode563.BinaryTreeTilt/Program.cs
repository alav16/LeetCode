using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode563.BinaryTreeTilt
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
        int result = 0;
        public int FindTilt(TreeNode root)
        {
            if (root == null)return 0;

            PostOrder(root);
            return result;
        }

        public int PostOrder(TreeNode node)
        {
            if (node == null) return 0;

            int left = PostOrder(node.left);
            int right = PostOrder(node.right);

            result += Math.Abs(left - right);

            return left + right + node.val;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2);
            root.right = new TreeNode(3);

            Solution solution = new Solution();
            int tilt = solution.FindTilt(root);

            Console.WriteLine($"Ծառի թեքությունը (tilt): {tilt}"); // Պետք է լինի 1
        }
    }
}
