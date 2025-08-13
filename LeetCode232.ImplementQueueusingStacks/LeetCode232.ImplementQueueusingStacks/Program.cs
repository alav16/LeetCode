using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode232.ImplementQueueusingStacks
{
    public class MyQueue
    {
        Stack<int> stack = new Stack<int>();
        Stack<int> stack1 = new Stack<int>();

        public MyQueue() { }

        public void Push(int x)
        {
            stack.Push(x);
        }

        public int Pop()
        {
            if (stack1.Count() == 0)
            {
                while (stack.Count > 0)
                {
                    int item = stack.Pop();
                    stack1.Push(item);
                }
            }

            return stack1.Pop();
        }

        public int Peek()
        {
            if (stack1.Count() == 0)
            {
                while (stack.Count() > 0)
                {
                    int item = stack.Pop();
                    stack1.Push(item);
                }
            }
            return stack1.Peek();
        }

        public bool Empty()
        {
            return stack.Count() == 0 && stack1.Count() == 0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyQueue queue = new MyQueue();
            Console.WriteLine("Ստեղծվել է նոր հերթ");

            // Ավելացնել տարրեր
            queue.Push(1);
            Console.WriteLine("Push(1): Ավելացվել է 1");
            queue.Push(2);
            Console.WriteLine("Push(2): Ավելացվել է 2");
            queue.Push(3);
            Console.WriteLine("Push(3): Ավելացվել է 3");

            // Ստուգել առաջին տարրը
            Console.WriteLine("Peek(): Առաջին տարրը՝ " + queue.Peek()); // Տպում է 1

            // Հեռացնել տարր
            int popped = queue.Pop();
            Console.WriteLine("Pop(): Հեռացված տարրը՝ " + popped); // Տպում է 1

            // Ստուգել առաջին տարրը նորից
            Console.WriteLine("Peek(): Առաջին տարրը՝ " + queue.Peek()); // Տպում է 2

            // Ստուգել, արդյոք հերթը դատարկ է
            Console.WriteLine("Empty(): Հերթը դատարկ է? " + queue.Empty()); // Տպում է False

            // Հեռացնել մնացած տարրերը
            queue.Pop(); // Հեռացնում է 2-ը
            Console.WriteLine("Pop(): Հեռացված տարրը՝ 2");
            queue.Pop(); // Հեռացնում է 3-ը
            Console.WriteLine("Pop(): Հեռացված տարրը՝ 3");

            // Ստուգել, արդյոք հերթը դատարկ է
            Console.WriteLine("Empty(): Հերթը դատարկ է? " + queue.Empty()); // Տպում է True

            // Փորձել Pop() դատարկ հերթից (կնետի բացառություն)
            try
            {
                queue.Pop();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Բացառություն: " + ex.Message); // Տպում է "Հերթը դատարկ է"
            }
        }
    }
}
