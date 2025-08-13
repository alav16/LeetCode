using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1302.DeepestLeavesSum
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
        public int DeepestLeavesSum(TreeNode root)
        {
            if (root == null) return 0;

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            int sum = 0;

            while (queue.Count > 0)
            {
                int size = queue.Count;
                sum = 0;
                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();
                    sum += node.val;
                    if (node.left != null) queue.Enqueue(node.left);
                    if (node.right != null)queue.Enqueue(node.right);
                }
            }
            return sum;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2);
            root.right = new TreeNode(3);
            root.left.left = new TreeNode(4);
            root.left.right = new TreeNode(5);
            root.right.right = new TreeNode(6);
            root.left.left.left = new TreeNode(7);
            root.right.right.right = new TreeNode(8);

            Solution solution = new Solution();
            int result = solution.DeepestLeavesSum(root);

            Console.WriteLine($"Deepest leaves sum: {result}"); // Արդյունք: 15 (7 + 8)
        }
    }
}
