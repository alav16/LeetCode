using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode116.PopulatingNextRightPointersinEachNode
{
    public class Node
    {
        public int val;
        public Node left;
        public Node right;
        public Node next;

        public Node() { }

        public Node(int _val)
        {
            val = _val;
        }

        public Node(int _val, Node _left, Node _right, Node _next)
        {
            val = _val;
            left = _left;
            right = _right;
            next = _next;
        }
    }
    public class Solution
    {
        public Node Connect(Node root)
        {
            if (root == null)return null;

            Node node = root;

            while (node.left != null)
            {
                Node current = node;

                while (current != null)
                {
                    current.left.next = current.right;

                    if (current.next != null)
                    {
                        current.right.next = current.next.left;
                    }
                    current = current.next;
                }
                node = node.left;
            }
            return root;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկում 1: [1,2,3,4,5,6,7]
            Node root = new Node(1);
            root.left = new Node(2);
            root.right = new Node(3);
            root.left.left = new Node(4);
            root.left.right = new Node(5);
            root.right.left = new Node(6);
            root.right.right = new Node(7);

            Node result = solution.Connect(root);

            // Տպել արդյունքը՝ ստուգելու next ցուցիչները
            Console.WriteLine("Փորձարկում 1:");
            PrintLevelOrder(result);
        }
        static void PrintLevelOrder(Node root)
        {
            if (root == null)
            {
                Console.WriteLine("null");
                return;
            }

            Node current = root;
            while (current != null)
            {
                Node level = current;
                string levelStr = "";
                while (level != null)
                {
                    levelStr += level.val + (level.next != null ? "->" : "->null");
                    level = level.next;
                }
                Console.WriteLine(levelStr);
                current = current.left; // Անցնել հաջորդ մակարդակ
            }
        }
    }
}
