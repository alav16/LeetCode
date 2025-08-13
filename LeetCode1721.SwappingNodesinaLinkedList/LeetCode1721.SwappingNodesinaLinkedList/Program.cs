using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1721.SwappingNodesinaLinkedList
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
        public ListNode SwapNodes(ListNode head, int k)
        {
            ListNode first = head;
            ListNode second = head;
            ListNode current = head;
            int size = 0;

            while (current.next != null)
            {
                size++;
                current = current.next;
            }

            for (int i = 1; i < k; i++)
            {
                first = first.next;
            }

            for (int i = 0; i < size - k + 1; i++)
            {
                second = second.next;
            }

            int tmp = second.val;
            second.val = first.val;
            first.val = tmp;
            return head;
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

            int k = 2;

            // Տպել սկզբնական ցուցակը
            Console.WriteLine("Սկզբնական ցուցակ: " + PrintList(head));

            // Կատարել SwapNodes
            Solution solution = new Solution();
            ListNode result = solution.SwapNodes(head, k);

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
