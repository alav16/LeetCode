using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1022.SumofRootToLeafBinaryNumbers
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
        private int sum = 0;
        public int SumRootToLeaf(TreeNode root)
        {
            if (root == null) return 0;

            DFS(root, 0);
            return sum;
        }

        private void DFS(TreeNode node, int cur)
        {
            if (node == null) return;

            cur = cur * 2 + node.val;

            if (node.left == null && node.right == null)
            {
                sum += cur;
            }
            DFS(node.left, cur);
            DFS(node.right, cur);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1,
        new TreeNode(0,
            new TreeNode(0),
            new TreeNode(1)),
        new TreeNode(1,
            new TreeNode(0),
            new TreeNode(1)));

            Solution solution = new Solution();
            int result = solution.SumRootToLeaf(root);

            Console.WriteLine("Sum of Root to Leaf Binary Numbers: " + result); // Output: 22
        }
    }
}
