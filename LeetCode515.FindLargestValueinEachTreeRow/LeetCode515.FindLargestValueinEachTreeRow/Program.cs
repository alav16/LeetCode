using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode515.FindLargestValueinEachTreeRow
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
        public IList<int> LargestValues(TreeNode root)
        {
            List<int> res = new List<int>();
            int max = int.MinValue;

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                int size = queue.Count;

                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();

                    max = Math.Max(node.val, max);

                    if (node.left != null) queue.Enqueue(node.left);
                    if (node.right != null) queue.Enqueue(node.right);
                }

                res.Add(max);
            }
            return res;
        }
        public void PrintTree(TreeNode root, int level = 0, string prefix = "")
        {
            if (root == null)
            {
                Console.WriteLine($"{new string(' ', level * 2)}{prefix}null");
                return;
            }
            Console.WriteLine($"{new string(' ', level * 2)}{prefix}{root.val}");
            PrintTree(root.left, level + 1, "L--- ");
            PrintTree(root.right, level + 1, "R--- ");
        }
    }



    //public class Solution
    //{
    //    public IList<int> LargestValues(TreeNode root)
    //    {
    //        // Արդյունքի ցուցակ
    //        List<int> res = new List<int>();

    //        // Եթե ծառը դատարկ է, վերադարձնել դատարկ ցուցակ
    //        if (root == null) return res;

    //        // Ստեղծել հերթ՝ BFS-ի համար
    //        Queue<TreeNode> queue = new Queue<TreeNode>();
    //        queue.Enqueue(root);

    //        // Անցնել ծառի մակարդակներով
    //        while (queue.Count > 0)
    //        {
    //            // Պահել մակարդակի չափը
    //            int size = queue.Count;
    //            // Գտնել ընթացիկ մակարդակի ամենամեծ արժեքը
    //            int max = int.MinValue;

    //            // Մշակել մակարդակի բոլոր node-երը
    //            for (int i = 0; i < size; ++i)
    //            {
    //                TreeNode node = queue.Dequeue();

    //                // Թարմացնել ամենամեծ արժեքը
    //                max = Math.Max(max, node.val);

    //                // Ավելացնել ձախ և աջ զավակները հերթին, եթե դրանք գոյություն ունեն
    //                if (node.left != null) queue.Enqueue(node.left);
    //                if (node.right != null) queue.Enqueue(node.right);
    //            }

    //            // Ավելացնել մակարդակի ամենամեծ արժեքը արդյունքի ցուցակին
    //            res.Add(max);
    //        }

    //        return res;
    //    }
    //}



    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(3);
            root.right = new TreeNode(2);
            root.left.left = new TreeNode(5);
            root.left.right = new TreeNode(3);
            root.right.right = new TreeNode(9);

            Solution solution = new Solution();

            Console.WriteLine("Տրված ծառը:");
            solution.PrintTree(root);

            IList<int> largest = solution.LargestValues(root);
            Console.WriteLine("\nՅուրաքանչյուր մակարդակի ամենամեծ արժեքները:");
            Console.WriteLine(string.Join(", ", largest));

        }
    }
}
