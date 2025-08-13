using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode706.DesignHashMap
{
    public class MyHashMap
    {
        private readonly int[] map;
        
        public MyHashMap()
        {
            map = new int[1000001];
            for (int i = 0; i < map.Length; i++)
            {
                map[i] = -1;
            }
        }

        public void Put(int key, int value)
        {
            map[key] = value;
        }

        public int Get(int key)
        {
            return map[key];
        }

        public void Remove(int key)
        {
            map[key] = -1;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyHashMap map = new MyHashMap();
            map.Put(10, 99);                // ավելացնում է key=10, value=99
            Console.WriteLine(map.Get(10)); // ➜ 99
            map.Remove(10);                 // հեռացնում է key=10
            Console.WriteLine(map.Get(10));
        }
    }
}
