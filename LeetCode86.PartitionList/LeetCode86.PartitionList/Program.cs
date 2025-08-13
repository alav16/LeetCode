using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode86.PartitionList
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
        public ListNode Partition(ListNode head, int x)
        {
            ListNode small = new ListNode(0);
            ListNode high = new ListNode(0);

            ListNode smallHead = small;
            ListNode highHead = high;

            while (head != null)
            {
                if (head.val < x)
                {
                    smallHead.next = head;
                    smallHead = smallHead.next;
                }
                else
                {
                    highHead.next = head;
                    highHead = highHead.next;
                }
                head = head.next;
            }
            smallHead.next = high.next;
            highHead.next = null;
            return small.next;
        }
    }
    internal class Program
    {
        static void PrintList(ListNode head)
        {
            if (head == null)
            {
                Console.WriteLine("null");
                return;
            }

            ListNode current = head;
            while (current != null)
            {
                Console.Write(current.val + " -> ");
                current = current.next;
            }
            Console.WriteLine("null");
        }
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            ListNode head1 = new ListNode(1);
            head1.next = new ListNode(4);
            head1.next.next = new ListNode(3);
            head1.next.next.next = new ListNode(2);
            head1.next.next.next.next = new ListNode(5);
            head1.next.next.next.next.next = new ListNode(2);

            Console.WriteLine("start list:");
            PrintList(head1);
            ListNode result1 = solution.Partition(head1, 3);
            Console.WriteLine("separeted list (x = 3):");
            PrintList(result1);
            Console.WriteLine();
        }
    }
}
