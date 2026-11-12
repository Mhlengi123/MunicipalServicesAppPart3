using System;

namespace MunicipalServicesApp.DataStructures
{
    /// <summary>
    /// Self-balancing AVL tree: after every insert the heights of the two subtrees of any node
    /// differ by at most one. Rotations restore the balance. Used to order requests by date submitted.
    /// </summary>
    public class AVLTree<TKey, TValue> where TKey : IComparable<TKey>
    {
        public BinaryNode<TKey, TValue> Root { get; private set; }
        public int Count { get; private set; }
        public int Rotations { get; private set; }

        public int Height
        {
            get { return Root == null ? 0 : Root.Height; }
        }

        public void Insert(TKey key, TValue value)
        {
            Root = Insert(Root, key, value);
        }

        private static int H(BinaryNode<TKey, TValue> n)
        {
            return n == null ? 0 : n.Height;
        }

        private static void Update(BinaryNode<TKey, TValue> n)
        {
            n.Height = 1 + Math.Max(H(n.Left), H(n.Right));
        }

        private BinaryNode<TKey, TValue> RotateRight(BinaryNode<TKey, TValue> y)
        {
            BinaryNode<TKey, TValue> x = y.Left;
            y.Left = x.Right;
            x.Right = y;
            Update(y);
            Update(x);
            Rotations++;
            return x;
        }

        private BinaryNode<TKey, TValue> RotateLeft(BinaryNode<TKey, TValue> x)
        {
            BinaryNode<TKey, TValue> y = x.Right;
            x.Right = y.Left;
            y.Left = x;
            Update(x);
            Update(y);
            Rotations++;
            return y;
        }

        private BinaryNode<TKey, TValue> Insert(BinaryNode<TKey, TValue> node, TKey key, TValue value)
        {
            if (node == null)
            {
                Count++;
                return new BinaryNode<TKey, TValue>(key, value);
            }

            int c = key.CompareTo(node.Key);
            if (c < 0) node.Left = Insert(node.Left, key, value);
            else if (c > 0) node.Right = Insert(node.Right, key, value);
            else { node.Value = value; return node; }

            Update(node);
            int balance = H(node.Left) - H(node.Right);

            if (balance > 1 && key.CompareTo(node.Left.Key) < 0)            // left-left
                return RotateRight(node);
            if (balance < -1 && key.CompareTo(node.Right.Key) > 0)          // right-right
                return RotateLeft(node);
            if (balance > 1 && key.CompareTo(node.Left.Key) > 0)            // left-right
            {
                node.Left = RotateLeft(node.Left);
                return RotateRight(node);
            }
            if (balance < -1 && key.CompareTo(node.Right.Key) < 0)          // right-left
            {
                node.Right = RotateRight(node.Right);
                return RotateLeft(node);
            }
            return node;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            BinaryNode<TKey, TValue> current = Root;
            while (current != null)
            {
                int c = key.CompareTo(current.Key);
                if (c == 0) { value = current.Value; return true; }
                current = c < 0 ? current.Left : current.Right;
            }
            value = default(TValue);
            return false;
        }
    }
}
