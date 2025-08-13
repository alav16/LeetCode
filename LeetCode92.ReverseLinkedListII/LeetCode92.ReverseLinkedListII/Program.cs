using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode92.ReverseLinkedListII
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
        public ListNode ReverseBetween(ListNode head, int left, int right)
        {
            ListNode dummy = new ListNode(0);
            dummy.next = head;

            ListNode curr = head;
            ListNode keep = dummy;

            for (int i = 0; i < left - 1; i++)
            {
                curr = curr.next;
                keep = keep.next;
            }

            ListNode head1 = curr;
            ListNode prev = null;

            for (int i = 0; i <= right - left; ++i)
            {
                ListNode next = curr.next;
                curr.next = prev;
                prev = curr;
                curr = next;
            }

            head1.next = curr;
            keep.next = prev;

            return dummy.next;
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

            Solution solution = new Solution();
            int left = 2, right = 4;
            ListNode newHead = solution.ReverseBetween(head, left, right);

            Console.WriteLine($"Reversing from position {left} to {right}:");
            PrintList(newHead);

        }
    }
}
