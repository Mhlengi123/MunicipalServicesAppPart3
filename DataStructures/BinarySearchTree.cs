using System;

namespace MunicipalServicesApp.DataStructures
{
    /// <summary>
    /// Plain (unbalanced) binary search tree. Smaller keys go left, larger keys go right.
    /// Used to look a service request up by its unique request number.
    /// </summary>
    public class BinarySearchTree<TKey, TValue> where TKey : IComparable<TKey>
    {
        public BinaryNode<TKey, TValue> Root { get; private set; }
        public int Count { get; private set; }
        /// <summary>Number of comparisons used by the most recent search.</summary>
        public int LastSearchSteps { get; private set; }

        public int Height
        {
            get { return TreeUtil.Height(Root); }
        }

        public void Insert(TKey key, TValue value)
        {
            if (Root == null)
            {
                Root = new BinaryNode<TKey, TValue>(key, value);
                Count = 1;
                return;
            }

            BinaryNode<TKey, TValue> current = Root;
            while (true)
            {
                int c = key.CompareTo(current.Key);
                if (c == 0) { current.Value = value; return; }
                if (c < 0)
                {
                    if (current.Left == null)
                    {
                        current.Left = new BinaryNode<TKey, TValue>(key, value);
                        Count++;
                        return;
                    }
                    current = current.Left;
                }
                else
                {
                    if (current.Right == null)
                    {
                        current.Right = new BinaryNode<TKey, TValue>(key, value);
                        Count++;
                        return;
                    }
                    current = current.Right;
                }
            }
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            LastSearchSteps = 0;
            BinaryNode<TKey, TValue> current = Root;
            while (current != null)
            {
                LastSearchSteps++;
                int c = key.CompareTo(current.Key);
                if (c == 0) { value = current.Value; return true; }
                current = c < 0 ? current.Left : current.Right;
            }
            value = default(TValue);
            return false;
        }
    }
}
