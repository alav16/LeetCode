using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode144.BinaryTreePreorderTraversal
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
        public IList<int> PreorderTraversal(TreeNode root)
        {
            List<int> list = new List<int>();
            Stack<TreeNode> stack = new Stack<TreeNode>();

            if (root == null) return list;
            stack.Push(root);

            while (stack.Count > 0)
            {
                TreeNode cur = stack.Pop();
                list.Add(cur.val);

                if (cur.right != null)
                {
                    stack.Push(cur.right);
                }

                if (cur.left != null)
                {
                    stack.Push(cur.left);
                }
            }

            return list;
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

            IList<int> result1 = solution.PreorderTraversal(root1);
            Console.WriteLine("Preorder Traversal : [" + string.Join(", ", result1) + "]");
        }
    }
}
