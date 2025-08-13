using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode606.ConstructStringfromBinaryTree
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
        public string Tree2str(TreeNode root)
        {
            StringBuilder str = new StringBuilder();
            if (root == null) return null;

            PreOrder(root, str);
            return str.ToString();
        }

        public void PreOrder(TreeNode node, StringBuilder str)
        {
            if (node == null) return;

            str.Append(node.val);

            if (node.left == null && node.right == null) return;

            if (node.left != null)
            {
                str.Append("(");
                PreOrder(node.left, str);
                str.Append(")");
            }

            if (node.right != null)
            {
                if (node.left == null)
                {
                    str.Append("()");
                }
                str.Append("(");
                PreOrder(node.right, str);
                str.Append(")");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2, new TreeNode(4), null);
            root.right = new TreeNode(3);

            Solution solution = new Solution();
            string result = solution.Tree2str(root);

            Console.WriteLine("Tree2str արդյունք:");
            Console.WriteLine(result);  // Պետք է լինի "1(2(4))(3)"
        }
    }
}
