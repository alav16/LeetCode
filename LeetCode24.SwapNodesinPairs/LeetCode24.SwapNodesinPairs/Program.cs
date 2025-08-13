using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode24.SwapNodesinPairs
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
        public ListNode SwapPairs(ListNode head)
        {
            if (head == null) return null;
            
            ListNode dummy = new ListNode(0);
            dummy.next = head;

            ListNode curr = dummy;

            while (curr.next != null && curr.next.next != null)
            {
                ListNode curr1 = curr.next;
                ListNode curr2 = curr.next.next;

                curr1.next = curr2.next;
                curr2.next = curr1;

                curr.next = curr2;
                curr = curr1;
            }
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
                       new ListNode(4))));

            Solution sol = new Solution();
            ListNode swapped = sol.SwapPairs(head);

            PrintList(swapped); // Output: 2 1 4 3
        }
    }
}
