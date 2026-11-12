using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.DataStructures
{
    /// <summary>Node shared by the BST, AVL tree and Red-Black tree.</summary>
    public class BinaryNode<TKey, TValue>
    {
        public TKey Key;
        public TValue Value;
        public BinaryNode<TKey, TValue> Left;
        public BinaryNode<TKey, TValue> Right;
        public int Height = 1;      // used by the AVL tree
        public bool IsRed;          // used by the Red-Black tree

        public BinaryNode(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    /// <summary>Traversals and measurements that work on any binary tree built from BinaryNode.</summary>
    public static class TreeUtil
    {
        public static List<TValue> InOrder<TKey, TValue>(BinaryNode<TKey, TValue> root)
        {
            List<TValue> result = new List<TValue>();
            In(root, result);
            return result;
        }

        private static void In<TKey, TValue>(BinaryNode<TKey, TValue> n, List<TValue> r)
        {
            if (n == null) return;
            In(n.Left, r);
            r.Add(n.Value);
            In(n.Right, r);
        }

        public static List<TValue> PreOrder<TKey, TValue>(BinaryNode<TKey, TValue> root)
        {
            List<TValue> result = new List<TValue>();
            Pre(root, result);
            return result;
        }

        private static void Pre<TKey, TValue>(BinaryNode<TKey, TValue> n, List<TValue> r)
        {
            if (n == null) return;
            r.Add(n.Value);
            Pre(n.Left, r);
            Pre(n.Right, r);
        }

        public static List<TValue> PostOrder<TKey, TValue>(BinaryNode<TKey, TValue> root)
        {
            List<TValue> result = new List<TValue>();
            Post(root, result);
            return result;
        }

        private static void Post<TKey, TValue>(BinaryNode<TKey, TValue> n, List<TValue> r)
        {
            if (n == null) return;
            Post(n.Left, r);
            Post(n.Right, r);
            r.Add(n.Value);
        }

        public static List<TValue> LevelOrder<TKey, TValue>(BinaryNode<TKey, TValue> root)
        {
            List<TValue> result = new List<TValue>();
            if (root == null) return result;
            Queue<BinaryNode<TKey, TValue>> q = new Queue<BinaryNode<TKey, TValue>>();
            q.Enqueue(root);
            while (q.Count > 0)
            {
                BinaryNode<TKey, TValue> n = q.Dequeue();
                result.Add(n.Value);
                if (n.Left != null) q.Enqueue(n.Left);
                if (n.Right != null) q.Enqueue(n.Right);
            }
            return result;
        }

        public static int Height<TKey, TValue>(BinaryNode<TKey, TValue> n)
        {
            if (n == null) return 0;
            return 1 + Math.Max(Height(n.Left), Height(n.Right));
        }
    }
}
