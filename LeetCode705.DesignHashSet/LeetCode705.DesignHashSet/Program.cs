using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode705.DesignHashSet
{
    public class MyHashSet
    {
        private readonly bool[] hashset;
        public MyHashSet()
        {
            hashset = new bool[1000001];
        }

        public void Add(int key)
        {
            hashset[key] = true;
        }

        public void Remove(int key)
        {
            hashset[key] = false;
        }

        public bool Contains(int key)
        {
            return hashset[key];
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyHashSet hashSet = new MyHashSet();

            // Փորձարկում
            hashSet.Add(1);
            hashSet.Add(2);
            Console.WriteLine($"Contains 1: {hashSet.Contains(1)}"); // true
            Console.WriteLine($"Contains 3: {hashSet.Contains(3)}"); // false
            hashSet.Add(2);
            Console.WriteLine($"Contains 2: {hashSet.Contains(2)}"); // true
            hashSet.Remove(2);
            Console.WriteLine($"Contains 2: {hashSet.Contains(2)}"); // false
            hashSet.Remove(2);
        }
    }
}
