using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace LeetCode207.CourseSchedule
{
    public class Solution
    {
        public bool CanFinish(int numCourses, int[][] prerequisites)
        {
            int[] indegree = new int[numCourses];
            List<int>[] adj = new List<int>[numCourses];
            for (int i = 0; i < numCourses; i++)
            {
                adj[i] = new List<int>();
            }

            foreach(var pair in prerequisites)
            {
                int course = pair[0];
                int prereq = pair[1];
                adj[prereq].Add(course);
                indegree[course]++;
            }

            Queue<int> queue = new Queue<int>();
            for (int i = 0;i < numCourses; i++)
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
                foreach(int v in adj[u])
                {
                    indegree[v]--;
                    if (indegree[v] == 0)
                    {
                        queue.Enqueue(v);
                    }
                }
            }

            return res.Count == numCourses;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            // Example 1: Should return true
            int numCourses1 = 2;
            int[][] prerequisites1 = new int[][]
            {
            new int[] { 1, 0 }
            };

            bool result1 = solution.CanFinish(numCourses1, prerequisites1);
            Console.WriteLine($"Can finish courses (example 1): {result1}"); // Expected: true

            // Example 2: Should return false
            int numCourses2 = 2;
            int[][] prerequisites2 = new int[][]
            {
            new int[] { 1, 0 },
            new int[] { 0, 1 }
            };

            bool result2 = solution.CanFinish(numCourses2, prerequisites2);
            Console.WriteLine($"Can finish courses (example 2): {result2}"); // Expected: false
        }
    }
}
