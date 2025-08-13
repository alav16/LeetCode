using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode637.AverageofLevelsinBinaryTree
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
        public IList<double> AverageOfLevels(TreeNode root)
        {
            List<double> result = new List<double>();
            if (root == null) return result;
            Queue<TreeNode> queue = new Queue<TreeNode>();

            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                int size = queue.Count;
                double levelSum = 0;

                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();

                    levelSum += node.val;

                    if (node.left != null)queue.Enqueue(node.left);
                    if (node.right != null)queue.Enqueue(node.right);
                }
                result.Add(levelSum / size);
            }
            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(3,
              new TreeNode(9),
              new TreeNode(20, new TreeNode(15), new TreeNode(7))
          );

            Solution solution = new Solution();
            IList<double> averages = solution.AverageOfLevels(root);

            Console.WriteLine("Level averages:");
            foreach (double avg in averages)
            {
                Console.WriteLine(avg);
            }

        }
    }
}
