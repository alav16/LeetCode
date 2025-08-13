using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode21.MergeTwoSortedLists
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
        public ListNode MergeTwoLists(ListNode list1, ListNode list2)
        {
            ListNode dummy = new ListNode(0);
            ListNode current = dummy;

            while (list1 != null && list2 != null)
            {
                if (list1.val <= list2.val)
                {
                    current.next = list1;
                    list1 = list1.next;
                }
                else
                {
                    current.next = list2;
                    list2 = list2.next;
                }
                current = current.next;
            }
            if (list1 != null)
            {
                current.next = list1;
            }

            if (list2 != null)
            {
                current.next = list2;
            }
            return dummy.next;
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

            // Թեստ 1: list1 = 1->2->4, list2 = 1->3->4
            ListNode list1 = new ListNode(1);
            list1.next = new ListNode(2);
            list1.next.next = new ListNode(4);

            ListNode list2 = new ListNode(1);
            list2.next = new ListNode(3);
            list2.next.next = new ListNode(4);

            Console.WriteLine("List1:");
            PrintList(list1);
            Console.WriteLine("List2:");
            PrintList(list2);
            ListNode result1 = solution.MergeTwoLists(list1, list2);
            Console.WriteLine("Merged List:");
            PrintList(result1);
            Console.WriteLine();


        }
    }
}
