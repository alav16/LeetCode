using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode145.BinaryTreePostorderTraversal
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
        public IList<int> PostorderTraversal(TreeNode root)
        {
            List<int> res = new List<int>();
            Stack<TreeNode> stack = new Stack<TreeNode>();
            if (root == null) return res;

            TreeNode cur = root;
            TreeNode prev = null;

            while (cur != null || stack.Count > 0)
            {
                while (cur != null)
                {
                    stack.Push(cur);
                    cur = cur.left;
                }

                cur = stack.Peek();

                if (cur.right == null || cur.right == prev)
                {
                    res.Add(cur.val);
                    stack.Pop();
                    prev = cur;
                    cur = null;
                }
                else
                {
                    cur = cur.right;
                }
            }
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկում 1: Ձեր ծառը [50, 30, 70, 20, 40, 60, 80]
            TreeNode root1 = new TreeNode(50);
            root1.left = new TreeNode(30);
            root1.right = new TreeNode(70);
            root1.left.left = new TreeNode(20);
            root1.left.right = new TreeNode(40);
            root1.right.left = new TreeNode(60);
            root1.right.right = new TreeNode(80);

            IList<int> result1 = solution.PostorderTraversal(root1);
            Console.WriteLine("Postorder Traversal (Ձեր ծառ): [" + string.Join(", ", result1) + "]");
        }
    }
}
