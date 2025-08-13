using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode2095.DeletetheMiddleNodeofaLinkedList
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
    public class Solution
    {
        public ListNode DeleteMiddle(ListNode head)
        {
            if (head == null || head.next == null) return null;
            ListNode prev = null;
            ListNode slow = head;
            ListNode fast = head;

            while (fast != null && fast.next != null)
            {
                prev = slow;
                slow = slow.next;
                fast = fast.next.next;
            }
            prev.next = slow.next;
            return head;
        }
    }
    internal class Program
    {
        static void PrintList(ListNode head)
        {
            while (head != null)
            {
                Console.Write(head.val + " ");
                head = head.next;
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            ListNode head = new ListNode(1,
            new ListNode(2,
                new ListNode(3,
                    new ListNode(4,
                        new ListNode(5)))));

            Console.WriteLine("Original list:");
            PrintList(head);

            Solution sol = new Solution();
            ListNode updated = sol.DeleteMiddle(head);

            Console.WriteLine("After deleting middle node:");
            PrintList(updated);

        }
    }
}
