using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode114.FlattenBinaryTreetoLinkedList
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
        public void Flatten(TreeNode root)
        {
            if (root == null) return;

            TreeNode tmpLeft = root.left;
            TreeNode tmpRight = root.right;

            root.left = null;

            Flatten(tmpLeft);
            Flatten(tmpRight);

            root.right = tmpLeft;
            TreeNode curr = root;
            while (curr.right != null) curr = curr.right;
            curr.right = tmpRight;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1,
      new TreeNode(2,
          new TreeNode(3),
          new TreeNode(4)
      ),
      new TreeNode(5,
          null,
          new TreeNode(6)
      )
  );

            Solution solution = new Solution();
            solution.Flatten(root);

            // Print the flattened tree (should be: 1 -> 2 -> 3 -> 4 -> 5 -> 6)
            TreeNode curr = root;
            while (curr != null)
            {
                Console.Write(curr.val);
                if (curr.right != null)
                    Console.Write(" -> ");
                curr = curr.right;
            }
        }
    }
}
