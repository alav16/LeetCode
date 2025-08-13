using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode203.RemoveLinkedListElements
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
        public ListNode RemoveElements(ListNode head, int val)
        {
            while (head != null && head.val == val)
            {
                head = head.next;
            }

            ListNode current = head;

            while (current != null && current.next != null)
            {
                if (current.next.val == val)
                {
                    current.next = current.next.next;
                }
                else
                {
                    current = current.next;
                }
            }

            return head;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            ListNode head = new ListNode(1);
            head.next = new ListNode(2);
            head.next.next = new ListNode(6);
            head.next.next.next = new ListNode(3);
            head.next.next.next.next = new ListNode(4);
            head.next.next.next.next.next = new ListNode(6);

            int val = 6;

            // Տպել սկզբնական ցուցակը
            Console.WriteLine("Սկզբնական ցուցակ: " + PrintList(head));
            Console.WriteLine($"Հեռացվող արժեք: {val}");

            // Կատարել RemoveElements
            Solution solution = new Solution();
            ListNode result = solution.RemoveElements(head, val);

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
