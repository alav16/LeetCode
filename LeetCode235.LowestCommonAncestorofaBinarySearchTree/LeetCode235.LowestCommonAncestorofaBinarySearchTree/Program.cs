using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode235.LowestCommonAncestorofaBinarySearchTree
{
    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int x) { val = x; }
    }
    public class Solution
    {
        public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q)
        {
            if (root == null) return null;

            int cur = root.val;

            if (cur < p.val && cur < q.val)
            {
                return LowestCommonAncestor(root.right, p, q);
            }

            if (cur > p.val && cur > q.val)
            {
                return LowestCommonAncestor(root.left, p, q);
            }

            return root;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(6);
            root.left = new TreeNode(2);
            root.right = new TreeNode(8);
            root.left.left = new TreeNode(0);
            root.left.right = new TreeNode(4);
            root.right.left = new TreeNode(7);
            root.right.right = new TreeNode(9);
            root.left.right.left = new TreeNode(3);
            root.left.right.right = new TreeNode(5);

            Solution solution = new Solution();

            TreeNode p = root.left; // 2
            TreeNode q = root.left.right; // 4

            TreeNode lca = solution.LowestCommonAncestor(root, p, q);

            Console.WriteLine($"LCA of {p.val} and {q.val} is: {lca.val}");
        }
    }
}
