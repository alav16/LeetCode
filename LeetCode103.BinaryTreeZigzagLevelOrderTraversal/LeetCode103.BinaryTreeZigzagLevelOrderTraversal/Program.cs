using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode103.BinaryTreeZigzagLevelOrderTraversal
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
        public IList<IList<int>> ZigzagLevelOrder(TreeNode root)
        {
            List<IList<int>> zig = new List<IList<int>>();
            if (root == null)return zig;

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            bool flag = false;

            while (queue.Count > 0)
            {
                int size = queue.Count;
                List<int> level = new List<int>();
                Stack<int> stack = new Stack<int>();

                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();

                    if (flag)
                    {
                        stack.Push(node.val);
                    }
                    else
                    {
                        level.Add(node.val);
                    }

                    if (node.left != null) queue.Enqueue(node.left);
                    if (node.right != null) queue.Enqueue(node.right);
                }

                while (stack.Count > 0)
                {
                    level.Add(stack.Pop());
                }

                zig.Add(level);
                flag = !flag;
            }
            return zig;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(3);
            root.left = new TreeNode(9);
            root.right = new TreeNode(20);
            root.right.left = new TreeNode(15);
            root.right.right = new TreeNode(7);

            Solution solution = new Solution();
            var result = solution.ZigzagLevelOrder(root);

            // Տպել արդյունքը
            Console.WriteLine("Zigzag Level Order Traversal:");
            foreach (var level in result)
            {
                Console.Write("[");
                Console.Write(string.Join(",", level));
                Console.WriteLine("]");

            }
        }
    }
}
