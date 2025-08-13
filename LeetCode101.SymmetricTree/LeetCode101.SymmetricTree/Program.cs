using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode101.SymmetricTree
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
        public bool IsSymmetric(TreeNode root)
        {
            if (root == null) return true;

            Queue<TreeNode> q1 = new Queue<TreeNode>();
            Queue<TreeNode> q2 = new Queue<TreeNode>();

            q1.Enqueue(root.left);
            q2.Enqueue(root.right);

            while (q1.Count > 0 && q2.Count > 0)
            {
                TreeNode cur1 = q1.Dequeue();
                TreeNode cur2 = q2.Dequeue();

                if (cur1 == null && cur2 == null) continue;

                if (cur1 == null || cur2 == null) return false;

                if (cur1.val != cur2.val) return false;

                q1.Enqueue(cur1.left);
                q1.Enqueue(cur1.right);
                q2.Enqueue(cur2.right);
                q2.Enqueue(cur2.left);
            }
            return true;
        }
        //public class Solution
        //{
        //    public bool IsSymmetric(TreeNode root)
        //    {
        //        if (root == null) return true;

        //        return IsMirror(root.left, root.right);
        //    }

        //    private bool IsMirror(TreeNode left, TreeNode right)
        //    {
        //        if (left == null && right == null) return true;
        //        if (left == null || right == null)return false;

        //        return left.val == right.val && IsMirror(left.left, right.right) && IsMirror(left.right, right.left);
        //    }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկում 1: Սիմետրիկ ծառ [1,2,2,3,4,4,3]
            TreeNode root1 = new TreeNode(1);
            root1.left = new TreeNode(2);
            root1.right = new TreeNode(2);
            root1.left.left = new TreeNode(3);
            root1.left.right = new TreeNode(4);
            root1.right.left = new TreeNode(4);
            root1.right.right = new TreeNode(3);

            bool result1 = solution.IsSymmetric(root1);
            Console.WriteLine("Փորձարկում 1 (սիմետրիկ ծառ [1,2,2,3,4,4,3]): " + result1); // true
        }
    }
}
