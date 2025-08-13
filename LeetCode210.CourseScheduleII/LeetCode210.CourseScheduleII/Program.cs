using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode210.CourseScheduleII
{
    public class Solution
    {
        public int[] FindOrder(int numCourses, int[][] prerequisites)
        {
            int[] indegree = new int[numCourses];
            List<int>[] adj = new List<int>[numCourses];

            for (int i = 0; i < numCourses; i++)
            {
                adj[i] = new List<int>();
            }

            foreach (var pair in prerequisites)
            {
                int course = pair[0];
                int prereq = pair[1];
                adj[prereq].Add(course);
                indegree[course]++;
            }

            Queue<int> queue = new Queue<int>();
            for (int i = 0; i < numCourses; i++)
            {
                if (indegree[i] == 0)
                {
                    queue.Enqueue(i);
                }
            }

            List<int> res = new List<int>();

            while (queue.Count > 0)
            {
                int u = queue.Dequeue();
                res.Add(u);
                foreach (int v in adj[u])
                {
                    indegree[v]--;
                    if (indegree[v] == 0)
                    {
                        queue.Enqueue(v);
                    }
                }
            }

            if (res.Count != numCourses)
            {
                return new int[0];
            }
            return res.ToArray();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var solution = new Solution();
            int numCourses1 = 2;
            int[][] prerequisites1 = new int[][] { new int[] { 1, 0 } };
            int[] result1 = solution.FindOrder(numCourses1, prerequisites1);
            Console.WriteLine($"Կարգ (example 1): [{string.Join(", ", result1)}]"); // [0, 1]

            // Թեստ 2
            int numCourses2 = 2;
            int[][] prerequisites2 = new int[][] { new int[] { 1, 0 }, new int[] { 0, 1 } };
            int[] result2 = solution.FindOrder(numCourses2, prerequisites2);
            Console.WriteLine($"Կարգ (example 2): [{string.Join(", ", result2)}]"); // []

            // Թեստ 3
            int numCourses3 = 4;
            int[][] prerequisites3 = new int[][] { new int[] { 1, 0 }, new int[] { 2, 0 }, new int[] { 3, 1 }, new int[] { 3, 2 } };
            int[] result3 = solution.FindOrder(numCourses3, prerequisites3);
            Console.WriteLine($"Կարգ (example 3): [{string.Join(", ", result3)}]"); // [0, 1, 2, 3] or [0, 2, 1, 3]
        }
    }
}
