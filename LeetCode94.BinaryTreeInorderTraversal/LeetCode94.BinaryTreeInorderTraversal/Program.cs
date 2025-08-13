using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode94.BinaryTreeInorderTraversal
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
        public IList<int> InorderTraversal(TreeNode root)
        {
            List<int> result = new List<int>();
            Stack<TreeNode> stack = new Stack<TreeNode>();
            if (root == null)return result;

            TreeNode cur = root;
            while (cur != null || stack.Count > 0)
            {
                while (cur != null)
                {
                    stack.Push(cur);
                    cur = cur.left;
                }

                cur = stack.Pop();
                result.Add(cur.val);
                cur = cur.right;
            }
            return result;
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

            IList<int> result1 = solution.InorderTraversal(root1);
            Console.WriteLine("Inorder Traversal (Ձեր ծառ): [" + string.Join(", ", result1) + "]");
        }
    }
}
