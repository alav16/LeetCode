using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode19.RemoveNthNodeFromEndofList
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
        public ListNode RemoveNthFromEnd(ListNode head, int n)
        {
            ListNode dummy = new ListNode(0);
            dummy.next = head;


            ListNode first = dummy;
            ListNode second = dummy;

            for (int i = 0; i < n; i++)
            {
                second = second.next;
            }

            while (second.next != null)
            {
                first = first.next;
                second = second.next;
            }

            first.next = first.next.next;
            return dummy.next;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ListNode head = new ListNode(1);
            head.next = new ListNode(2);
            head.next.next = new ListNode(3);
            head.next.next.next = new ListNode(4);
            head.next.next.next.next = new ListNode(5);

            int n = 2;

            // Տպել սկզբնական ցուցակը
            Console.WriteLine("Սկզբնական ցուցակ: " + PrintList(head));
            Console.WriteLine($"Հեռացվող հանգույց (վերջից {n}-րդ):");

            // Կատարել RemoveNthFromEnd
            Solution solution = new Solution();
            ListNode result = solution.RemoveNthFromEnd(head, n);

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
