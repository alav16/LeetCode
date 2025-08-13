using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode501.FindModeinBinarySearchTree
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
        public int[] FindMode(TreeNode root)
        {
            if (root == null)return new int[0];

            Dictionary<int, int> freq = new Dictionary<int, int>();

            InOrder(root, freq);

            int maxfreq = 0;

            foreach(var count in freq.Values)
            {
                if (count > maxfreq)
                {
                    maxfreq = count;
                }
            }

            List<int> modes = new List<int>();
            foreach(var mode in freq)
            {
                if (mode.Value == maxfreq)
                {
                    modes.Add(mode.Key);
                }
            }
            return modes.ToArray();
        }

        public void InOrder(TreeNode node, Dictionary<int, int> freq)
        {
            if (node == null) return;

            InOrder(node.left, freq);

            if (freq.ContainsKey(node.val))
            {
                freq[node.val]++;
            }
            else
            {
                freq[node.val] = 1;
            }

            InOrder(node.right, freq);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1);
            root.right = new TreeNode(2);
            root.right.left = new TreeNode(2);

            Solution solution = new Solution();
            int[] modes = solution.FindMode(root);

            Console.WriteLine("Mode(s): " + string.Join(", ", modes));

            // Ուրիշ օրինակ՝ բոլոր արժեքները տարբեր են
            TreeNode root2 = new TreeNode(3, new TreeNode(1), new TreeNode(4));
            int[] modes2 = solution.FindMode(root2);
            Console.WriteLine("Mode(s) for second tree: " + string.Join(", ", modes2));

            // Ուրիշ օրինակ՝ բոլոր արժեքները նույնը
            TreeNode root3 = new TreeNode(5, new TreeNode(5), new TreeNode(5));
            int[] modes3 = solution.FindMode(root3);
            Console.WriteLine("Mode(s) for third tree: " + string.Join(", ", modes3));
        }
    }
}
