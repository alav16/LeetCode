using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode225.ImplementStackusingQueues
{
    public class MyStack
    {
        Queue<int> q = new Queue<int>();

        public MyStack() 
        {
        }

        public void Push(int x)
        {
            q.Enqueue(x);
            int k = q.Count;
            for (int i = 0; i < k - 1; i++)
            {
                int f = q.Dequeue();
                q.Enqueue(f);
            }
        }

        public int Pop()
        {
            return q.Dequeue();
        }

        public int Top()
        {
            return q.Peek();
        }

        public bool Empty()
        {
            return q.Count == 0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyStack stack = new MyStack();

            // Ավելացնել տարրեր ստեքում
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            Console.WriteLine("Ավելացրել ենք 1, 2, 3 ստեքում");

            // Ստուգել վերին տարրը
            Console.WriteLine("Վերին տարրը (Top): " + stack.Top()); // Պետք է տպի 3

            // Հեռացնել տարր
            int popped = stack.Pop();
            Console.WriteLine("Հեռացված տարրը (Pop): " + popped); // Պետք է տպի 3

            // Ստուգել վերին տարրը նորից
            Console.WriteLine("Վերին տարրը (Top) հեռացումից հետո: " + stack.Top()); // Պետք է տպի 2

            // Ստուգել, արդյոք ստեքը դատարկ է
            Console.WriteLine("Ստեքը դատարկ է? " + stack.Empty()); // Պետք է տպի False

            // Հեռացնել ևս երկու տարր
            stack.Pop(); // Հեռացնում է 2-ը
            stack.Pop(); // Հեռացնում է 1-ը
            Console.WriteLine("Հեռացրել ենք բոլոր տարրերը");

            // Ստուգել, արդյոք ստեքը դատարկ է
            Console.WriteLine("Ստեքը դատարկ է? " + stack.Emty());
        }
    }
}
