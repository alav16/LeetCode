using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode237.DeleteNodeinaLinkedList
{ 
    public class ListNode 
    {
        public int val;
        public ListNode next;
        public ListNode(int x) { val = x; }
    }

    public class Solution
    {
        public void DeleteNode(ListNode node)
        {
            node.val = node.next.val;
            node.next = node.next.next;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Ստեղծել ցուցակ՝ 4 -> 5 -> 1 -> 9
            ListNode head = new ListNode(4);
            head.next = new ListNode(5);
            head.next.next = new ListNode(1);
            head.next.next.next = new ListNode(9);

            // Տպել ցուցակը մինչև ջնջումը
            Console.WriteLine("Ցուցակը մինչև ջնջումը:");
            PrintList(head);

            // Ջնջել 5 արժեքով հանգույցը
            ListNode nodeToDelete = head.next; // 5
            solution.DeleteNode(nodeToDelete);

            // Տպել ցուցակը ջնջումից հետո
            Console.WriteLine("Ցուցակը ջնջումից հետո:");
            PrintList(head);
        }

        static void PrintList(ListNode head)
        {
            ListNode current = head;
            while (current != null)
            {
                Console.Write(current.val + " -> ");
                current = current.next;
            }
            Console.WriteLine("null");
        }
    }
}
