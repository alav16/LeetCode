using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode1290.ConvertBinaryNumberinaLinkedListtoInteger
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
        public int GetDecimalValue(ListNode head)
        {
            int res = 0;

            ListNode cur = head;

            while (cur != null)
            {
                res *= 2;
                res += cur.val;
                cur = cur.next;
            }
            return res;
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
            head.next = new ListNode(0);
            head.next.next = new ListNode(1);

            // Տպել ցուցակը
            Console.WriteLine("Կապակցված ցուցակ (երկուական):");
            PrintList(head);

            // Կանչել GetDecimalValue մեթոդը
            Solution solution = new Solution();
            int result = solution.GetDecimalValue(head);

            // Տպել տասնորդական արդյունքը
            Console.WriteLine($"Համարժեք տասնորդական թիվ: {result}");
        }
    }
}
