using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode107.BinaryTreeLevelOrderTraversalII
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
        public IList<IList<int>> LevelOrderBottom(TreeNode root)
        {
            List<IList<int>> res = new List<IList<int>>();

            if (root == null) return res;

            Queue<TreeNode> queue = new Queue<TreeNode>();

            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                List<int> level = new List<int>();
                int size = queue.Count;

                for (int i = 0; i < size; i++)
                {
                    TreeNode cur = queue.Dequeue();

                    level.Add(cur.val);

                    if (cur.left != null)
                    {
                        queue.Enqueue(cur.left);
                    }

                    if (cur.right != null)
                    {
                        queue.Enqueue(cur.right);
                    }
                    //level.Add(cur.val);
                }
                res.Insert(0, level);
            }
            return res;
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

            IList<IList<int>> result1 = solution.LevelOrderBottom(root1);
            Console.WriteLine("Փորձարկում 1:");
            foreach (var level in result1)
            {
                Console.WriteLine("  [" + string.Join(",", level) + "]");
            }
        }
    }
}
