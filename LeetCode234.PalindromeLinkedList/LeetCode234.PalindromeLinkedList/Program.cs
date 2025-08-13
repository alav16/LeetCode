using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode234.PalindromeLinkedList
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
        public bool IsPalindrome(ListNode head)
        {
            if (head == null || head.next == null) return true;
            
            ListNode slow = head;
            ListNode fast = head;

            while (fast != null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;
            }
            if (fast != null)
            {
                slow = slow.next;
            }

            slow = Reverse(slow);
            fast = head;

            while (slow != null)
            {
                if (head.val != slow.val)
                {
                    return false;
                }
                head = head.next;
                slow = slow.next;
            }
            return true;
        }
        public ListNode Reverse(ListNode head)
        {
            ListNode prev = null;
            ListNode cur = head;
            ListNode next = cur.next;

            while (cur != null)
            {
                next = cur.next;
                cur.next = prev;
                prev = cur;
                cur = next;
            }
            return prev;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            ListNode head = new ListNode(1);
            head.next = new ListNode(2);
            head.next.next = new ListNode(3);
            head.next.next.next = new ListNode(2);
            head.next.next.next.next = new ListNode(1);

            bool isPalindrome = solution.IsPalindrome(head);
            Console.WriteLine(isPalindrome);
        }
    }
}
