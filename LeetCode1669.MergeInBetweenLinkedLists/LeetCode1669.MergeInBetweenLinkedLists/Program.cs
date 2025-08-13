using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1669.MergeInBetweenLinkedLists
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
        public ListNode GetTail(ListNode head)
        {
            ListNode tail = head;

            while (tail.next != null)
            {
                tail = tail.next;
            }
            return tail;
        }

        public ListNode MergeInBetween(ListNode list1, int a, int b, ListNode list2)
        {
            ListNode head = list2;
            ListNode tail = GetTail(head);
            ListNode current1 = list1;
            ListNode current2 = list1;

            for (int i = 0; i < a - 1; i++)
            {
                current1 = current1.next;
            }

            for (int i = 0; i < b; i++)
            {
                current2 = current2.next;
            }

            current1.next = head;
            tail.next = current2.next;
            return list1;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ListNode list1 = new ListNode(0);
            list1.next = new ListNode(1);
            list1.next.next = new ListNode(2);
            list1.next.next.next = new ListNode(3);
            list1.next.next.next.next = new ListNode(4);
            list1.next.next.next.next.next = new ListNode(5);

            // Ստեղծել list2: [100,101,102]
            ListNode list2 = new ListNode(100);
            list2.next = new ListNode(101);
            list2.next.next = new ListNode(102);

            int a = 2;
            int b = 4;

            // Տպել սկզբնական list1
            Console.WriteLine("Սկզբնական list1: " + PrintList(list1));
            Console.WriteLine("list2: " + PrintList(list2));

            // Կատարել MergeInBetween
            Solution solution = new Solution();
            ListNode result = solution.MergeInBetween(list1, a, b, list2);

            // Տպել արդյունքը
            Console.WriteLine("Փոփոխված ցուցակ: " + PrintList(result));
        }
        static string PrintList(ListNode head)
        {
            List<string> values = new List<string>();
            ListNode current = head;
            while (current != null)
            {
                values.Add(current.val.ToString());
                current = current.next;
            }
            return "[" + string.Join(",", values) + "]";
        }
    }
}
