using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode111.MinimumDepthofBinaryTree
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
        public int MinDepth(TreeNode root)
        {
            if (root == null) return 0;
            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            int depth = 1;
            while (queue.Count > 0)
            {
                int size = queue.Count;

                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();
                    if (node.left == null && node.right == null) return depth;

                    if (node.left != null) queue.Enqueue(node.left);
                    if (node.right != null) queue.Enqueue(node.right);
                }
                depth++;
            }
            return depth;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկում 1: [3,9,20,null,null,15,7]
            TreeNode root1 = new TreeNode(3);
            root1.left = new TreeNode(9);
            root1.right = new TreeNode(20);
            root1.right.left = new TreeNode(15);
            root1.right.right = new TreeNode(7);

            int minDepth1 = solution.MinDepth(root1);
            Console.WriteLine("Փորձարկում 1: Նվազագույն խորություն = " + minDepth1); // Սպասվող ելք՝ 2
        }
    }
}
