using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode104.MaximumDepthofBinaryTree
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
        public int MaxDepth(TreeNode root)
        {
            if (root == null) return 0;

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            int height = 0;

            while (queue.Count > 0)
            {
                height++;
                
                for (int i = 0; i < queue.Count; i++)
                {
                    TreeNode cur = queue.Dequeue();
                    if (cur.left != null)
                    {
                        queue.Enqueue(cur.left);
                    }
                    if (cur.right != null)
                    {
                        queue.Enqueue(cur.right);
                    }
                }
            }
            return height;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկում 1: LeetCode օրինակ [3,9,20,null,null,15,7]
            TreeNode root1 = new TreeNode(3);
            root1.left = new TreeNode(9);
            root1.right = new TreeNode(20);
            root1.right.left = new TreeNode(15);
            root1.right.right = new TreeNode(7);

            int result1 = solution.MaxDepth(root1);
            Console.WriteLine("Փորձարկում 1 ([3,9,20,null,null,15,7]): " + result1); // 3
        }
    }
}
