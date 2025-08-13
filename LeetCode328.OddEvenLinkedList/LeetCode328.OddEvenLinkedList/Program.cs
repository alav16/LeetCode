using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode328.OddEvenLinkedList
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
        public ListNode OddEvenList(ListNode head)
        {
            ListNode odd = head;
            ListNode even = head.next;
            ListNode tmp = even;

            while (even != null && even.next != null)
            {
                odd.next = even.next;
                odd = odd.next;

                even.next = odd.next;
                even = even.next;
            }

            odd.next = tmp;
            return head;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ListNode head = new ListNode(1,
                        new ListNode(2,
                        new ListNode(3,
                        new ListNode(4,
                        new ListNode(5)))));

            // Կանչում ենք լուծումը
            Solution sol = new Solution();
            ListNode result = sol.OddEvenList(head);

            // Տպում ենք արդյունքը
            PrintList(result);
        }
        static void PrintList(ListNode head)
        {
            while (head != null)
            {
                Console.Write(head.val);
                if (head.next != null)
                    Console.Write(" -> ");
                head = head.next;
            }
            Console.WriteLine();
        }
    }
}
