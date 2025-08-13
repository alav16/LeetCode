using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode199.BinaryTreeRightSideView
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
        public IList<int> RightSideView(TreeNode root)
        {
            List<int> result = new List<int>();
            if (root == null) return result;
            Queue<TreeNode> queue = new Queue<TreeNode>();

            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                int size = queue.Count;
                int last = 0;

                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();

                    last = node.val;

                    if (node.left != null)  queue.Enqueue(node.left);
                    if (node.right != null) queue.Enqueue(node.right);
                }
                result.Add(last);
            }
            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Ծառ 1: [1,2,3,null,5,null,4]
            TreeNode root1 = new TreeNode(1);
            root1.left = new TreeNode(2);
            root1.right = new TreeNode(3);
            root1.left.right = new TreeNode(5);
            root1.right.right = new TreeNode(4);

            Console.WriteLine("Փորձարկում ծառով [1,2,3,null,5,null,4]:");
            IList<int> result1 = solution.RightSideView(root1);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Արդյունք: [{string.Join(", ", result1)}]");
            Console.ResetColor();
            Console.WriteLine();

            // Ծառ 2: [1,null,3]
            TreeNode root2 = new TreeNode(1);
            root2.right = new TreeNode(3);

            Console.WriteLine("Փորձարկում ծառով [1,null,3]:");
            IList<int> result2 = solution.RightSideView(root2);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Արդյունք: [{string.Join(", ", result2)}]");
            Console.ResetColor();
            Console.WriteLine();

            // Դատարկ ծառ
            Console.WriteLine("Փորձարկում դատարկ ծառով:");
            IList<int> result3 = solution.RightSideView(null);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Արդյունք: [{string.Join(", ", result3)}]");
            Console.ResetColor();
        }
    }
}
