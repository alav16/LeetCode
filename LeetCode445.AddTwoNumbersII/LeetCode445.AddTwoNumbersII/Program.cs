using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode445.AddTwoNumbersII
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
            Stack<int> stack1 = AddStack(l1);
            Stack<int> stack2 = AddStack(l2);

            ListNode result = null;
            int carry = 0;

            while (stack1.Count > 0 || stack2.Count > 0 || carry > 0)
            {
                int sum = carry;

                if (stack1.Count > 0)
                {
                    sum += stack1.Pop();
                }

                if (stack2.Count > 0)
                {
                    sum += stack2.Pop();
                }

                ListNode node = new ListNode(sum % 10);
                node.next = result;
                result = node;
                

                carry = sum / 10;
            }
            return result;
        }

        private Stack<int> AddStack(ListNode list)
        {
            Stack<int> st = new Stack<int>();

            while (list != null)
            {
                st.Push(list.val);
                list = list.next;
            }
            return st;
        }
    }
    internal class Program
    {
        static void PrintList(ListNode node)
        {
            while (node != null)
            {
                Console.Write(node.val + " ");
                node = node.next;
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            ListNode l1 = new ListNode(7, new ListNode(2, new ListNode(4, new ListNode(3))));
            ListNode l2 = new ListNode(5, new ListNode(6, new ListNode(4)));

            Solution solution = new Solution();
            ListNode result = solution.AddTwoNumbers(l1, l2);

            Console.WriteLine("Result:");
            PrintList(result); // Output: 7 8 0 7 (7243 + 564 = 7807)
            Console.ReadLine();
        }
    }
}
