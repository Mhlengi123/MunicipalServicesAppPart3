using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.DataStructures
{
    /// <summary>
    /// Binary min-heap stored in a list (parent of i is (i-1)/2). The "smallest" item according to the
    /// supplied comparison is always at index 0, so the most urgent request is available in O(1)
    /// and removed in O(log n). (PriorityQueue&lt;T&gt; does not exist in .NET Framework.)
    /// </summary>
    public class MinHeap<T>
    {
        private readonly List<T> data = new List<T>();
        private readonly Comparison<T> compare;

        public MinHeap(Comparison<T> comparison)
        {
            if (comparison == null) throw new ArgumentNullException("comparison");
            compare = comparison;
        }

        public int Count
        {
            get { return data.Count; }
        }

        public void Insert(T item)
        {
            data.Add(item);
            SiftUp(data.Count - 1);
        }

        public T Peek()
        {
            if (data.Count == 0) throw new InvalidOperationException("The heap is empty.");
            return data[0];
        }

        public T ExtractMin()
        {
            if (data.Count == 0) throw new InvalidOperationException("The heap is empty.");
            T min = data[0];
            int last = data.Count - 1;
            data[0] = data[last];
            data.RemoveAt(last);
            if (data.Count > 0) SiftDown(0);
            return min;
        }

        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (compare(data[i], data[parent]) >= 0) break;
                Swap(i, parent);
                i = parent;
            }
        }

        private void SiftDown(int i)
        {
            int n = data.Count;
            while (true)
            {
                int left = 2 * i + 1;
                int right = left + 1;
                int smallest = i;
                if (left < n && compare(data[left], data[smallest]) < 0) smallest = left;
                if (right < n && compare(data[right], data[smallest]) < 0) smallest = right;
                if (smallest == i) break;
                Swap(i, smallest);
                i = smallest;
            }
        }

        private void Swap(int a, int b)
        {
            T tmp = data[a];
            data[a] = data[b];
            data[b] = tmp;
        }
    }
}
