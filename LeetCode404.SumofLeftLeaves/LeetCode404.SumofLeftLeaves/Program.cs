using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode404.SumofLeftLeaves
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
        public int SumOfLeftLeaves(TreeNode root)
        {
            if (root == null) return 0;

            int sum = 0;
            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                TreeNode node = queue.Dequeue();

                if (node.left != null)
                {
                    if (node.left.left == null && node.left.right == null)
                    {
                        sum += node.left.val;
                    }
                    else
                    {
                        queue.Enqueue(node.left);
                    }
                }
                if (node.right != null)
                {
                    queue.Enqueue(node.right);
                }
            }
            return sum;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(3);
            root.left = new TreeNode(9);
            root.right = new TreeNode(20, new TreeNode(15), new TreeNode(7));

            Solution solution = new Solution();
            int sum = solution.SumOfLeftLeaves(root);

            Console.WriteLine("Sum of left leaves: " + sum); // Պետք է տպի 24
        }
    }
}
