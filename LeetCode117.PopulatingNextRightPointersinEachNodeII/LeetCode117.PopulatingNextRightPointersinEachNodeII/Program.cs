using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode117.PopulatingNextRightPointersinEachNodeII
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
            if (root == null) return null;
            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                int size = queue.Count;
                Node prev = null;

                for (int i = 0; i < size; i++)
                {
                    Node cur = queue.Dequeue();
                   
                    if (prev != null)
                    {
                        prev.next = cur;
                    }

                    prev = cur;

                    if (cur.left != null)
                    {
                        queue.Enqueue(cur.left);
                    }
                    if (cur.right != null)
                    {
                        queue.Enqueue(cur.right);
                    }
                }
            }
            return root;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Փորձարկում 1: [1,2,3,4,5,null,7]
            Node root = new Node(1);
            root.left = new Node(2);
            root.right = new Node(3);
            root.left.left = new Node(4);
            root.left.right = new Node(5);
            root.right.right = new Node(7);

            Node result = solution.Connect(root);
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
                // Անցնել հաջորդ մակարդակ՝ օգտագործելով ձախ կամ աջ զավակ
                current = current.left ?? current.right;
            }
        }
    }
}
