using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode102.BinaryTreeLevelOrderTraversal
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
        public IList<IList<int>> LevelOrder(TreeNode root)
        {
            List<IList<int>> res = new List<IList<int>>();
            Queue<TreeNode> queue = new Queue<TreeNode>();

            if (root == null)return res;

            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                List<int> level = new List<int>();
                int size = queue.Count;
                
                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();

                    if (node.left != null) queue.Enqueue(node.left);
                    if (node.right != null) queue.Enqueue(node.right);

                    level.Add(node.val);
                }
                res.Add(level);
            }
            return res;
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
            var result = solution.LevelOrder(root);

            // Print result
            Console.WriteLine("Level Order Traversal:");
            foreach (var level in result)
            {
                Console.Write("[");
                Console.Write(string.Join(",", level));
                Console.WriteLine("]");
            }
        }
    }
}
