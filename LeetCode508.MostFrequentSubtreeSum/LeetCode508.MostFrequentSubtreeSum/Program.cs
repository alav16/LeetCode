using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode508.MostFrequentSubtreeSum
{
    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }
    public class Solution
    {
        private Dictionary<int, int> dic = new Dictionary<int, int>();
        public int[] FindFrequentTreeSum(TreeNode root)
        {
            if (root == null)return new int[0];

            Postorder(root);

            int maxFreq = 0;

            foreach(var kvp in dic)
            {
                if(kvp.Value > maxFreq)
                {
                    maxFreq = kvp.Value;
                }
            }

            List<int> res = new List<int>();
            foreach(var kvp in dic)
            {
                if(kvp.Value == maxFreq)
                {
                    res.Add(kvp.Key);
                }
            }
            return res.ToArray();
        }

        private int Postorder(TreeNode node)
        {
            if (node == null) return 0;

            int leftSum = Postorder(node.left);
            int rightSum = Postorder(node.right);

            int sum = node.val + leftSum + rightSum;
            if (dic.ContainsKey(sum))
            {
                dic[sum]++;
            }
            else
            {
                dic[sum] = 1;
            }
            return sum;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(5,
       new TreeNode(2),
       new TreeNode(-3)
   );

            Solution solution = new Solution();
            int[] result = solution.FindFrequentTreeSum(root);

            Console.WriteLine("Most frequent subtree sum(s):");
            foreach (int sum in result)
            {
                Console.WriteLine(sum);
            }
        }
    }
}
