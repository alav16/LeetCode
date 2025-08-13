using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode142.LinkedListCycleII
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int x) 
        {
            val = x;
            next = null;
        }
    }

    public class Solution
    {
        public ListNode DetectCycle(ListNode head)
        {
            ListNode slow = head;
            ListNode fast = head;

            while (fast != null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;

                if (slow == fast)
                {
                    break;
                }
            }

            if (fast == null || fast.next == null)
            {
                return null;
            }
            slow = head;
            while (slow != fast)
            {
                slow = slow.next;
                fast = fast.next;
            }
            return slow;
        }
    }
    internal class Program
    {

        static void Main(string[] args)
        {
            Solution solution = new Solution();

            ListNode head1 = new ListNode(1);
            head1.next = new ListNode(2);
            head1.next.next = new ListNode(3);

            Console.WriteLine("Առանց ցիկլի ցուցակ:");
            PrintList(head1);
            ListNode result1 = solution.DetectCycle(head1);
            Console.WriteLine("Ցիկլի մուտքի հանգույց: " + (result1 == null ? "null" : result1.val.ToString()));
            Console.WriteLine();

            // Թեստ 2: Ցուցակ ցիկլով: 1 -> 2 -> 3 -> 4 -> 2
            ListNode head2 = new ListNode(1);
            head2.next = new ListNode(2);
            head2.next.next = new ListNode(3);
            head2.next.next.next = new ListNode(4);
            head2.next.next.next.next = head2.next; // 4 -> 2 (ցիկլ)

            Console.WriteLine("Ցիկլով ցուցակ:");
            PrintList(head2, true);
            ListNode result2 = solution.DetectCycle(head2);
            Console.WriteLine("Ցիկլի մուտքի հանգույց: " + (result2 == null ? "null" : result2.val.ToString()));
        }
    }
}
