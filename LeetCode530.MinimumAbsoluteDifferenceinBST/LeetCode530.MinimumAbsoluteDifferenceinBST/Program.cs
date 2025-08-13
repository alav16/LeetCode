using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode530.MinimumAbsoluteDifferenceinBST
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
        public int GetMinimumDifference(TreeNode root)
        {
            List<int> res = new List<int>();
            if (root == null)return 0;
            InOrder(root, res);

            int min = int.MaxValue;

            for (int i = 0; i < res.Count - 1; i++)
            {
                int cur = res[i + 1] - res[i];
                if (cur < min) min = cur;
            }
            return min;
        }
        public void InOrder(TreeNode node, List<int> res)
        {
            if (node == null) return;
            InOrder(node.left, res);
            res.Add(node.val);
            InOrder(node.right, res);
        }
        public void PrintTree(TreeNode root, int level = 0, string prefix = "")
        {
            if (root == null)
            {
                Console.WriteLine($"{new string(' ', level * 2)}{prefix}null");
                return;
            }
            Console.WriteLine($"{new string(' ', level * 2)}{prefix}{root.val}");
            PrintTree(root.left, level + 1, "L--- ");
            PrintTree(root.right, level + 1, "R--- ");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Թեստ 1: [4,2,6,1,3]
            TreeNode root1 = new TreeNode(4);
            root1.left = new TreeNode(2);
            root1.right = new TreeNode(6);
            root1.left.left = new TreeNode(1);
            root1.left.right = new TreeNode(3);

            Console.WriteLine("Թեստ 1: ծառ [4,2,6,1,3]");
            Console.WriteLine("Ծառի կառուցվածք:");
            solution.PrintTree(root1);
            int result1 = solution.GetMinimumDifference(root1);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Նվազագույն բացարձակ տարբերություն: {result1}");
            Console.ResetColor();
            Console.WriteLine();

        }
    }
}
