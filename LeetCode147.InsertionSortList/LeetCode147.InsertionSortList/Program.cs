using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode147.InsertionSortList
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
        public ListNode InsertionSortList(ListNode head)
        {
            if (head == null || head.next == null) return head;

            ListNode dummy = new ListNode(0);

            ListNode current = head;

            while (current != null)
            {
                ListNode next = current.next;
                ListNode prev = dummy;
                while (prev.next != null && prev.next.val < current.val)
                {
                    prev = prev.next;
                }
                current.next = prev.next;
                prev.next = current;
                current = next;
            }
            return dummy.next;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ListNode head = new ListNode(5);
            head.next = new ListNode(1);
            head.next.next = new ListNode(4);
            head.next.next.next = new ListNode(2);
            head.next.next.next.next = new ListNode(3);

            // Տպել սկզբնական ցուցակը
            Console.WriteLine("Սկզբնական ցուցակ: " + PrintList(head));

            // Կատարել InsertionSortList
            Solution solution = new Solution();
            ListNode result = solution.InsertionSortList(head);

            // Տպել արդյունքը
            Console.WriteLine("Տեսակավորված ցուցակ: " + PrintList(result));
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
