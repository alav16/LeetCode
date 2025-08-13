//Space: O(w), որտեղ w-ն ծառի առավելագույն լայնությունն է (queue չափը):
//Time O(n), որտեղ n-ը հանգույցների թիվն է, քանի որ ստուգվում է յուրաքանչյուր հանգույց:
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode965.UnivaluedBinaryTree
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
        public bool IsUnivalTree(TreeNode root)
        {
            if (root == null) return true;  
            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            int rootVal = root.val;

            while (queue.Count > 0)
            {
                int size = queue.Count;

                TreeNode node = queue.Dequeue();

                if (node.val != rootVal)//aystegh chenq karogh grel node.val == rootVal , qani vor miangamic talis e true ev durs e galisel chi stugum mnacacy
                {
                    return false;
                } 

                if (node.left != null) queue.Enqueue(node.left);
                if (node.right != null) queue.Enqueue(node.right);
            }
            return true;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //                                 / \
            //                                1   1
            TreeNode root1 = new TreeNode(1,
                                new TreeNode(1),
                                new TreeNode(1));

            // Create a non-univalued binary tree: 2
            //                                      / \
            //                                     2   5
            TreeNode root2 = new TreeNode(2,
                                new TreeNode(2),
                                new TreeNode(5));

            Solution solution = new Solution();

            Console.WriteLine("Tree 1 is univalued: " + solution.IsUnivalTree(root1)); // true
            Console.WriteLine("Tree 2 is univalued: " + solution.IsUnivalTree(root2)); // false
        }
    }
}
