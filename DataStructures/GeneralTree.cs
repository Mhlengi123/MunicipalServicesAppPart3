using System.Collections.Generic;

namespace MunicipalServicesApp.DataStructures
{
    /// <summary>A node of an ordinary (n-ary) tree: one parent, any number of children.</summary>
    public class GeneralTreeNode
    {
        public string Label;
        public object Tag;
        public GeneralTreeNode Parent;
        public List<GeneralTreeNode> Children = new List<GeneralTreeNode>();

        public GeneralTreeNode(string label, object tag)
        {
            Label = label;
            Tag = tag;
        }

        public GeneralTreeNode AddChild(string label, object tag)
        {
            GeneralTreeNode child = new GeneralTreeNode(label, tag);
            child.Parent = this;
            Children.Add(child);
            return child;
        }

        public GeneralTreeNode FindChild(string label)
        {
            foreach (GeneralTreeNode c in Children)
                if (c.Label == label) return c;
            return null;
        }
    }

    /// <summary>Basic tree used to show the municipality hierarchy: Municipality - Department - Area - Request.</summary>
    public class GeneralTree
    {
        public GeneralTreeNode Root { get; private set; }

        public GeneralTree(string rootLabel)
        {
            Root = new GeneralTreeNode(rootLabel, null);
        }

        public int CountNodes()
        {
            return Count(Root);
        }

        private static int Count(GeneralTreeNode n)
        {
            int total = 1;
            foreach (GeneralTreeNode c in n.Children) total += Count(c);
            return total;
        }
    }
}
