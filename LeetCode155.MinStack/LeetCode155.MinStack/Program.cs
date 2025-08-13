using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode155.MinStack
{
    public class MinStack
    {
        Stack<int> stack;
        Stack<int> minStack;

        public MinStack()
        {
            stack = new Stack<int>();
            minStack = new Stack<int>();
        }

        public void Push(int val)
        {
            stack.Push(val);

            if (minStack.Count == 0 || val <= minStack.Peek())
            {
                minStack.Push(val);
            }
        }

        public void Pop()
        {
            if (minStack.Count == 0) return;
           
            int popStack = stack.Pop();

            if (popStack == minStack.Peek())
            {
                minStack.Pop();
            }
        }

        public int Top()
        {
            if (stack.Count == 0) throw new InvalidOperationException("Stack empty");
            return stack.Peek();
        }

        public int GetMin()
        {
            if (minStack.Count == 0) throw new InvalidOperationException("Stack empty");
            return minStack.Peek();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MinStack minStack = new MinStack();

            minStack.Push(-2);
            minStack.Push(0);
            minStack.Push(-3);

            Console.WriteLine("Current minimum: " + minStack.GetMin()); // ➜ -3

            minStack.Pop();

            Console.WriteLine("Top element: " + minStack.Top());       // ➜ 0
            Console.WriteLine("Current minimum: " + minStack.GetMin()); // ➜ -2

            // Optional: to show the full internal state (not part of standard usage)
            // Just for understanding
            Console.WriteLine("Test completed.");
        }
    }
}
