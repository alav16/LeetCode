using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode2.AddTwoNumbers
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
        public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
        {
            ListNode result = new ListNode(0);
            ListNode ptr = result;

            int carry = 0;

            while(l1 != null || l2 != null || carry > 0)
            {
                int sum = carry;

                if (l1 != null)
                {
                    sum += l1.val;
                    l1 = l1.next;
                }

                if (l2 != null)
                {
                    sum += l2.val;
                    l2 = l2.next;
                }

                carry = sum / 10;
                sum = sum % 10;

                ptr.next = new ListNode(sum);
                ptr = ptr.next;

                if (carry == 1)
                {
                    ptr.next = new ListNode(1);
                }
            }
            return result.next;
        }
    }
    internal class Program
    {
        static void PrintList(ListNode head)
        {
            while (head != null)
            {
                Console.Write(head.val + " ");
                head = head.next;
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            ListNode l1 = new ListNode(2, new ListNode(4, new ListNode(3)));
            // Number 465 = 5 → 6 → 4
            ListNode l2 = new ListNode(5, new ListNode(6, new ListNode(4)));

            Solution solution = new Solution();
            ListNode sum = solution.AddTwoNumbers(l1, l2);

            Console.WriteLine("Sum of numbers:");
            PrintList(sum); // Output: 7 → 0 → 8
        }
    }
}
