using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode655.PrintBinaryTree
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
    public class Solution //Time Ընդհանուր՝ O(n + 2^h):        Space Ընդհանուր՝ O(h × 2^h):
    {
        public IList<IList<string>> PrintTree(TreeNode root) //O(rows × columns) = O(2^h), որտեղ h-ը ծառի բարձրությունն է:
        {
            int rows = CalculateHeight(root);
            int columns = (int)Math.Pow(2, rows) - 1;

            List<List<string>> res = new List<List<string>>();

            for (int i = 0; i < rows; i++)
            {
                List<string> column = new List<string>();
                for (int j = 0; j < columns; j++)
                {
                    column.Add("");
                }
                res.Add(column);
            }

            DFS(root, 0, 0, columns - 1, res);

            return res.Cast<IList<string>>().ToList();
        }

        public void DFS(TreeNode node, int row, int start, int end, List<List<string>> res)//DFS: O(n), քանի որ յուրաքանչյուր հանգույց այցելվում է մեկ անգամ:
        {
            if (node == null) return;

            int mid = (start + end) / 2;
            res[row][mid] = node.val.ToString();

            DFS(node.left, row + 1, start, mid - 1, res);
            DFS(node.right, row + 1, mid + 1, end, res);
        }

        public int CalculateHeight(TreeNode root)//CalculateHeight: O(n), որտեղ n-ը հանգույցների թիվն է:
        {
            if (root == null) return 0;
            return 1+ Math.Max(CalculateHeight(root.left), CalculateHeight(root.right));
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1,
                new TreeNode(2, null, new TreeNode(4)),
                new TreeNode(3));

            Solution solution = new Solution();
            var result = solution.PrintTree(root);

            foreach (var row in result)
            {
                Console.WriteLine(string.Join(" ", row));
            }
        }
    }
}
