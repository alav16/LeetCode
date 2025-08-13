using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode61.RotateList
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
        public ListNode RotateRight(ListNode head, int k)
        {
            if (head == null) return head;

            ListNode cur = head;
            int size = 1;
            while (cur.next != null)
            {
                cur = cur.next;
                size++;
            }

            cur.next = head;

            k = k % size;

            k = size - (k % size);

            while (k > 0)
            {
                cur = cur.next;
                k--;
            }
            ListNode newHead = cur.next;
            cur.next = null;
            return newHead;
        }

    }
    internal class Program
    {
        static void PrintList(ListNode head)
        {
            ListNode current = head;
            while (current != null)
            {
                Console.Write(current.val);
                if (current.next != null)
                    Console.Write(" -> ");
                current = current.next;
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            ListNode head = new ListNode(1);
            head.next = new ListNode(2);
            head.next.next = new ListNode(3);
            head.next.next.next = new ListNode(4);
            head.next.next.next.next = new ListNode(5);

            // Տպել սկզբնական ցուցակը
            Console.WriteLine("Սկզբնական ցուցակ:");
            PrintList(head);

            // Կանչել RotateRight մեթոդը k = 2-ով
            Solution solution = new Solution();
            int k = 2;
            ListNode newHead = solution.RotateRight(head, k);

            // Տպել պտտված ցուցակը
            Console.WriteLine($"Պտտված ցուցակ ({k} քայլով):");
            PrintList(newHead);
        }
    }
}
