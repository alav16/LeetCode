using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode958.CheckCompletenessofaBinaryTree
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
        public bool IsCompleteTree(TreeNode root)
        {
            bool found = false;
            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                TreeNode node = queue.Dequeue();
                if (node == null)
                {
                    found = true;
                }
                else
                {
                    if (found) return false;
                    queue.Enqueue(node.left);
                    queue.Enqueue(node.right);
                }
            }
            return true;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //     1
            //    / \
            //   2   3
            //  / \  /
            // 4  5 6
            TreeNode root = new TreeNode(1,
       new TreeNode(2,
           new TreeNode(4),
           new TreeNode(5)
       ),
       new TreeNode(3,
           new TreeNode(6),
           null
       )
   );

            Solution solution = new Solution();
            bool isComplete = solution.IsCompleteTree(root);
            Console.WriteLine("Is the binary tree complete? " + (isComplete ? "Yes" : "No"));
        }
    }
}
