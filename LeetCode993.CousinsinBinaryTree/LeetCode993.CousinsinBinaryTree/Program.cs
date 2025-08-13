using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode993.CousinsinBinaryTree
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
        public bool IsCousins(TreeNode root, int x, int y)
        {
            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                int size = queue.Count;
                int count = 0;

                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();
                    if (node.val == x || node.val == y)
                    {
                        count++;
                    }
                    if (node.left != null && node.right != null)
                    {
                        if ((node.left.val == x && node.right.val == y) 
                           || (node.right.val == x && node.left.val == y)) return false;
                    }

                    if (node.left != null) queue.Enqueue(node.left);
                    if (node.right != null) queue.Enqueue(node.right);
                }
                if (count == 1)
                {
                    return false;
                }
                if (count == 2)
                {
                    return true;
                }
            }
            return false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2);
            root.right = new TreeNode(3);
            root.left.right = new TreeNode(4);
            root.right.right = new TreeNode(5);

            int x = 5;
            int y = 4;

            Solution solution = new Solution();
            bool result = solution.IsCousins(root, x, y);

            Console.WriteLine($"Are {x} and {y} cousins? {result}"); // Արդյունք: true
        }
    }
}
