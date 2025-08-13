using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode173.BinarySearchTreeIterator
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
    public class BSTIterator
    {
        Stack<TreeNode> stack = new Stack<TreeNode>();
        public BSTIterator(TreeNode root)
        {
            InOrder(root);
        }
        public void InOrder(TreeNode node)
        {
            while(node != null)
            {
                stack.Push(node);
                node = node.left;
            }
        }

        public int Next()
        {
            TreeNode top = stack.Pop();
            InOrder(top.right);
            return top.val;
        }

        public bool HasNext()
        {
            return stack.Count > 0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(7);
            root.left = new TreeNode(3);
            root.right = new TreeNode(15);
            root.right.left = new TreeNode(9);
            root.right.right = new TreeNode(20);

            Console.WriteLine("Փորձարկում ծառով [7,3,15,null,null,9,20]:");
            BSTIterator iterator = new BSTIterator(root);

            // Կանչել Next() և HasNext() մի քանի անգամ
            while (iterator.HasNext())
            {
                int value = iterator.Next();
            }
            Console.WriteLine();

            // Փորձարկել դատարկ ծառ
            Console.WriteLine("Փորձարկում դատարկ ծառով:");
            BSTIterator emptyIterator = new BSTIterator(null);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"HasNext: {emptyIterator.HasNext()}");
            Console.ResetColor();
        }
    }
}
