using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.DataStructures
{
    public class GraphEdge
    {
        public string From;
        public string To;
        public double Weight;

        public GraphEdge(string from, string to, double weight)
        {
            From = from;
            To = to;
            Weight = weight;
        }
    }

    /// <summary>
    /// Weighted, undirected graph stored as an adjacency list. Vertices are service areas and edges
    /// are road links (weight = distance in km). Supports breadth-first search, depth-first search
    /// and a minimum spanning tree (Kruskal's algorithm with union-find).
    /// </summary>
    public class Graph
    {
        private readonly Dictionary<string, List<GraphEdge>> adjacency =
            new Dictionary<string, List<GraphEdge>>(StringComparer.OrdinalIgnoreCase);
        private readonly List<GraphEdge> edges = new List<GraphEdge>();

        public int VertexCount
        {
            get { return adjacency.Count; }
        }

        public int EdgeCount
        {
            get { return edges.Count; }
        }

        public List<string> Vertices
        {
            get
            {
                List<string> v = new List<string>(adjacency.Keys);
                v.Sort(StringComparer.OrdinalIgnoreCase);
                return v;
            }
        }

        public bool HasVertex(string v)
        {
            return v != null && adjacency.ContainsKey(v);
        }

        public void AddVertex(string v)
        {
            if (!adjacency.ContainsKey(v)) adjacency[v] = new List<GraphEdge>();
        }

        public void AddEdge(string a, string b, double weight)
        {
            AddVertex(a);
            AddVertex(b);
            edges.Add(new GraphEdge(a, b, weight));
            adjacency[a].Add(new GraphEdge(a, b, weight));
            adjacency[b].Add(new GraphEdge(b, a, weight));
        }

        private List<string> Neighbours(string v)
        {
            List<string> result = new List<string>();
            foreach (GraphEdge e in adjacency[v]) result.Add(e.To);
            result.Sort(StringComparer.OrdinalIgnoreCase);
            return result;
        }

        /// <summary>Breadth-first search: visits vertices level by level (fewest road links first).</summary>
        public List<KeyValuePair<string, int>> BreadthFirst(string start)
        {
            List<KeyValuePair<string, int>> order = new List<KeyValuePair<string, int>>();
            if (!HasVertex(start)) return order;

            HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Queue<KeyValuePair<string, int>> queue = new Queue<KeyValuePair<string, int>>();
            visited.Add(start);
            queue.Enqueue(new KeyValuePair<string, int>(start, 0));

            while (queue.Count > 0)
            {
                KeyValuePair<string, int> current = queue.Dequeue();
                order.Add(current);
                foreach (string next in Neighbours(current.Key))
                {
                    if (visited.Add(next))
                        queue.Enqueue(new KeyValuePair<string, int>(next, current.Value + 1));
                }
            }
            return order;
        }

        /// <summary>Depth-first search: follows one road as far as possible before backtracking.</summary>
        public List<string> DepthFirst(string start)
        {
            List<string> order = new List<string>();
            if (!HasVertex(start)) return order;
            HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Visit(start, visited, order);
            return order;
        }

        private void Visit(string v, HashSet<string> visited, List<string> order)
        {
            visited.Add(v);
            order.Add(v);
            foreach (string next in Neighbours(v))
                if (!visited.Contains(next)) Visit(next, visited, order);
        }

        /// <summary>Kruskal's algorithm: repeatedly take the cheapest edge that does not form a cycle.</summary>
        public List<GraphEdge> MinimumSpanningTree(out double totalWeight)
        {
            List<GraphEdge> sorted = new List<GraphEdge>(edges);
            sorted.Sort(delegate (GraphEdge a, GraphEdge b)
            {
                int c = a.Weight.CompareTo(b.Weight);
                if (c != 0) return c;
                c = string.Compare(a.From, b.From, StringComparison.OrdinalIgnoreCase);
                return c != 0 ? c : string.Compare(a.To, b.To, StringComparison.OrdinalIgnoreCase);
            });

            Dictionary<string, string> parent = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string v in adjacency.Keys) parent[v] = v;

            List<GraphEdge> tree = new List<GraphEdge>();
            totalWeight = 0;
            foreach (GraphEdge e in sorted)
            {
                string ra = Find(parent, e.From);
                string rb = Find(parent, e.To);
                if (string.Equals(ra, rb, StringComparison.OrdinalIgnoreCase)) continue; // would create a cycle
                parent[ra] = rb;
                tree.Add(e);
                totalWeight += e.Weight;
                if (tree.Count == adjacency.Count - 1) break;
            }
            return tree;
        }

        private static string Find(Dictionary<string, string> parent, string v)
        {
            while (!string.Equals(parent[v], v, StringComparison.OrdinalIgnoreCase))
            {
                parent[v] = parent[parent[v]];   // path compression
                v = parent[v];
            }
            return v;
        }
    }
}
