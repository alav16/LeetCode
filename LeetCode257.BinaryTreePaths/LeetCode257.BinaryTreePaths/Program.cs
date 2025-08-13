using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode257.BinaryTreePaths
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
        public IList<string> BinaryTreePaths(TreeNode root)
        {
            List<string> res = new List<string>();
            if (root == null) return res;
            string path = "";
            DFS(root, path, res);
            return res;
        }

        public void DFS(TreeNode node, string path, List<string> res)
        {
            if (node == null) return;

            path += node.val;
            if (node.left == null && node.right == null)
            {
                res.Add(path);
            }

            if (node.left != null) DFS(node.left, path + "->", res);
            if (node.right != null) DFS(node.right, path + "->", res);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2);
            root.right = new TreeNode(3);
            root.left.right = new TreeNode(5);

            Solution solution = new Solution();

            IList<string> paths = solution.BinaryTreePaths(root);

            Console.WriteLine("All root-to-leaf paths:");
            foreach (string path in paths)
            {
                Console.WriteLine(path);
            }
        }
    }
}
