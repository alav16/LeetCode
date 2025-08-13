using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode129.SumRoottoLeafNumbers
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
        public int SumNumbers(TreeNode root)
        {
            if (root == null) return 0;
            return DFS(root, 0);
        }

        public int DFS(TreeNode node, int num)
        {
            if (node == null) return 0;

            num = num * 10 + node.val;

            if (node.right == null && node.left == null)
            {
                return num;
            }

            int left = DFS(node.left, num);
            int right = DFS(node.right, num);

            return left + right;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Ծառ 1: [1,2,3]
            TreeNode root1 = new TreeNode(1);
            root1.left = new TreeNode(2);
            root1.right = new TreeNode(3);

            Console.WriteLine("Փորձարկում ծառով [1,2,3]:");
            int result1 = solution.SumNumbers(root1);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Թվերի գումար: {result1}");
            Console.ResetColor();
            Console.WriteLine();

            // Ծառ 2: [4,9,0,5,1]
            TreeNode root2 = new TreeNode(4);
            root2.left = new TreeNode(9);
            root2.right = new TreeNode(0);
            root2.left.left = new TreeNode(5);
            root2.left.right = new TreeNode(1);

            Console.WriteLine("Փորձարկում ծառով [4,9,0,5,1]:");
            int result2 = solution.SumNumbers(root2);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Թվերի գումար: {result2}");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
