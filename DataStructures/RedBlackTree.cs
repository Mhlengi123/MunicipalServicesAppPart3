using System;

namespace MunicipalServicesApp.DataStructures
{
    /// <summary>
    /// Red-Black tree (left-leaning variant). Every node is red or black, the root is black,
    /// no red node has a red child, and every path from the root to a null link contains the same
    /// number of black nodes. Used to keep requests sorted by location.
    /// </summary>
    public class RedBlackTree<TKey, TValue> where TKey : IComparable<TKey>
    {
        public BinaryNode<TKey, TValue> Root { get; private set; }
        public int Count { get; private set; }

        public int Height
        {
            get { return TreeUtil.Height(Root); }
        }

        private static bool IsRed(BinaryNode<TKey, TValue> n)
        {
            return n != null && n.IsRed;
        }

        public void Insert(TKey key, TValue value)
        {
            Root = Insert(Root, key, value);
            Root.IsRed = false;                      // the root is always black
        }

        private BinaryNode<TKey, TValue> Insert(BinaryNode<TKey, TValue> h, TKey key, TValue value)
        {
            if (h == null)
            {
                Count++;
                BinaryNode<TKey, TValue> fresh = new BinaryNode<TKey, TValue>(key, value);
                fresh.IsRed = true;                  // new nodes start red
                return fresh;
            }

            int c = key.CompareTo(h.Key);
            if (c < 0) h.Left = Insert(h.Left, key, value);
            else if (c > 0) h.Right = Insert(h.Right, key, value);
            else h.Value = value;

            if (IsRed(h.Right) && !IsRed(h.Left)) h = RotateLeft(h);
            if (IsRed(h.Left) && IsRed(h.Left.Left)) h = RotateRight(h);
            if (IsRed(h.Left) && IsRed(h.Right)) FlipColors(h);
            return h;
        }

        private static BinaryNode<TKey, TValue> RotateLeft(BinaryNode<TKey, TValue> h)
        {
            BinaryNode<TKey, TValue> x = h.Right;
            h.Right = x.Left;
            x.Left = h;
            x.IsRed = h.IsRed;
            h.IsRed = true;
            return x;
        }

        private static BinaryNode<TKey, TValue> RotateRight(BinaryNode<TKey, TValue> h)
        {
            BinaryNode<TKey, TValue> x = h.Left;
            h.Left = x.Right;
            x.Right = h;
            x.IsRed = h.IsRed;
            h.IsRed = true;
            return x;
        }

        private static void FlipColors(BinaryNode<TKey, TValue> h)
        {
            h.IsRed = true;
            h.Left.IsRed = false;
            h.Right.IsRed = false;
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

        /// <summary>Number of black nodes on the path from the root down the left side.</summary>
        public int BlackHeight()
        {
            int count = 0;
            BinaryNode<TKey, TValue> n = Root;
            while (n != null)
            {
                if (!n.IsRed) count++;
                n = n.Left;
            }
            return count;
        }

        public int RedNodeCount()
        {
            return CountRed(Root);
        }

        private static int CountRed(BinaryNode<TKey, TValue> n)
        {
            if (n == null) return 0;
            return (n.IsRed ? 1 : 0) + CountRed(n.Left) + CountRed(n.Right);
        }
    }
}
