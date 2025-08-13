using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode100.SameTree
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
    //public class Solution
    //{
    //    public bool IsSameTree(TreeNode p, TreeNode q)
    //    {
    //        if (p == null && q == null)return true;
    //        if (p == null || q == null)return false;

    //        return p.val == q.val && IsSameTree(p.left, q.left) && IsSameTree(p.right, q.right);
    //    }
    //}

    public class Solution
    {
        public bool IsSameTree(TreeNode p, TreeNode q)
        {
            if (p == null && q == null) return true;
            if (p == null || q == null) return false;

            Queue<TreeNode> queue1 = new Queue<TreeNode>();
            Queue<TreeNode> queue2 = new Queue<TreeNode>();

            queue1.Enqueue(p);
            queue2.Enqueue(q);

            
            while (queue1.Count > 0 && queue2.Count > 0)
            {
                if (queue1.Count != queue2.Count) return false;

                TreeNode cur1 = queue1.Dequeue();
                TreeNode cur2 = queue2.Dequeue();

                if (cur1.val != cur2.val) return false;

                if (cur1.left != null && cur2.left != null)
                {
                    queue1.Enqueue(cur1.left);
                    queue2.Enqueue(cur2.left);
                }
                else if (cur1.left != cur2.left) return false;

                if (cur1.right != null && cur2.right != null)
                {
                    queue1.Enqueue(cur1.right);
                    queue2.Enqueue(cur2.right);
                }
                else if (cur1.right != cur2.right) return false;
            }
            return true;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկում 1: Նույն ծառեր [50, 30, 70, 20, 40, 60, 80]
            TreeNode p1 = new TreeNode(50);
            p1.left = new TreeNode(30);
            p1.right = new TreeNode(70);
            p1.left.left = new TreeNode(20);
            p1.left.right = new TreeNode(40);
            p1.right.left = new TreeNode(60);
            p1.right.right = new TreeNode(80);

            TreeNode q1 = new TreeNode(50);
            q1.left = new TreeNode(30);
            q1.right = new TreeNode(70);
            q1.left.left = new TreeNode(20);
            q1.left.right = new TreeNode(40);
            q1.right.left = new TreeNode(60);
            q1.right.right = new TreeNode(80);

            bool result1 = solution.IsSameTree(p1, q1);
            Console.WriteLine("Փորձարկում 1 (նույն ծառեր): " + result1); // true
        }
    }
}
