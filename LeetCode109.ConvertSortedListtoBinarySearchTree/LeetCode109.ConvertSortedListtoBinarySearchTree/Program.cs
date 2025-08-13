using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode109.ConvertSortedListtoBinarySearchTree
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }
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
        public TreeNode SortedListToBST(ListNode head)
        {
            if (head == null) return null;
            if (head.next == null) return new TreeNode(head.val);

            ListNode slow = head;
            ListNode fast = head;
            ListNode prev = null;

            while(fast != null && fast.next != null)
            {
                prev = slow;
                slow = slow.next;
                fast = fast.next.next;
            }

            TreeNode root = new TreeNode(slow.val);
            prev.next = null;

            root.left = SortedListToBST(head);
            root.right = SortedListToBST(slow.next);
            return root;
        }
    }

    internal class Program
    {
        private static void PrintInorder(TreeNode node, List<int> result)
        {
            if (node == null) return;
            PrintInorder(node.left, result);
            result.Add(node.val);
            PrintInorder(node.right, result);
        }

        private static ListNode CreateList(int[] values)
        {
            if (values.Length == 0) return null;
            ListNode head = new ListNode(values[0]);
            ListNode current = head;
            for (int i = 1; i < values.Length; i++)
            {
                current.next = new ListNode(values[i]);
                current = current.next;
            }
            return head;
        }

        private static void PrintList(ListNode head)
        {
            List<int> values = new List<int>();
            while (head != null)
            {
                values.Add(head.val);
                head = head.next;
            }
            Console.WriteLine("  List: " + string.Join(",", values));
        }
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            List<int> inorderResult = new List<int>();

            // Փորձարկում 1: LeetCode օրինակ [-10,-3,0,5,9]
            int[] values1 = { -10, -3, 0, 5, 9 };
            ListNode head1 = CreateList(values1);
            Console.WriteLine("Փորձարկում 1:");
            PrintList(head1); // List: -10,-3,0,5,9
            TreeNode root1 = solution.SortedListToBST(head1);
            inorderResult.Clear();
            PrintInorder(root1, inorderResult);
            Console.WriteLine("  Inorder: " + string.Join(",", inorderResult)); // [-10,-3,0,5,9]
        }
    }
}
