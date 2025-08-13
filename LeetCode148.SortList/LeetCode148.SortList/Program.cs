using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode148.SortList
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
        public ListNode SortList(ListNode head)
        {
            if (head == null || head.next == null) return head;
            ListNode slow = head;
            ListNode fast = head;
            ListNode tmp = head;
            while(fast != null && fast.next != null)
            {
                tmp = slow;
                slow = slow.next;
                fast = fast.next.next;
            }
            tmp.next = null;

            ListNode left = SortList(head);
            ListNode right = SortList(slow);
            return Merge(left, right);
        }

        public ListNode Merge(ListNode left, ListNode right)
        {
            ListNode merged = new ListNode(0);
            ListNode cur = merged;

            while (left != null && right != null)
            {
                if (left.val < right.val)
                {
                    cur.next = left;
                    left = left.next;
                }
                else
                {
                    cur.next = right;
                    right = right.next;
                }
                cur = cur.next;
            }
            if (left != null)
            {
                cur.next = left;
            }
            if (right != null)
            {
                {
                    cur.next = right;
                }
            }
            return merged.next;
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

            // Թեստ 1: 4 -> 2 -> 1 -> 3
            ListNode list1 = new ListNode(4);
            list1.next = new ListNode(2);
            list1.next.next = new ListNode(1);
            list1.next.next.next = new ListNode(3);

            Console.WriteLine("Original List:");
            PrintList(list1);
            ListNode sortedList1 = solution.SortList(list1);
            Console.WriteLine("Sorted List:");
            PrintList(sortedList1);
            Console.WriteLine();

            // Թեստ 2: -1 -> 5 -> 3 -> 4 -> 0
            ListNode list2 = new ListNode(-1);
            list2.next = new ListNode(5);
            list2.next.next = new ListNode(3);
            list2.next.next.next = new ListNode(4);
            list2.next.next.next.next = new ListNode(0);

            Console.WriteLine("Original List:");
            PrintList(list2);
            ListNode sortedList2 = solution.SortList(list2);
            Console.WriteLine("Sorted List:");
            PrintList(sortedList2);
            Console.WriteLine();

            // Թեստ 3: Դատարկ ցուցակ
            ListNode list3 = null;
            Console.WriteLine("Original List:");
            PrintList(list3);
            ListNode sortedList3 = solution.SortList(list3);
            Console.WriteLine("Sorted List:");
            PrintList(sortedList3);
        }
    }
}
