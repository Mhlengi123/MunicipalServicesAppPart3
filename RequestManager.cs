using System;
using System.Collections.Generic;
using MunicipalServicesApp.DataStructures;

namespace MunicipalServicesApp
{
    public enum ViewMode
    {
        ById = 0,          // Binary Search Tree
        ByDate = 1,        // AVL Tree
        ByLocation = 2,    // Red-Black Tree
        ByUrgency = 3      // Min-Heap
    }

    /// <summary>
    /// Owns all service requests and keeps every data structure in step:
    /// BST (by ID), AVL tree (by date), Red-Black tree (by location), min-heap (by urgency),
    /// a general tree (department hierarchy) and a graph (service-area road network).
    /// </summary>
    public sealed class RequestManager
    {
        private static RequestManager instance;

        public static RequestManager Instance
        {
            get
            {
                if (instance == null) instance = new RequestManager();
                return instance;
            }
        }

        public static readonly string[] Categories = { "Sanitation", "Roads", "Utilities" };
        public const string DefaultArea = "Durban Central";

        public readonly List<ServiceRequest> Requests = new List<ServiceRequest>();
        public readonly BinarySearchTree<int, ServiceRequest> ById = new BinarySearchTree<int, ServiceRequest>();
        public readonly AVLTree<DateKey, ServiceRequest> ByDate = new AVLTree<DateKey, ServiceRequest>();
        public readonly RedBlackTree<string, ServiceRequest> ByLocation = new RedBlackTree<string, ServiceRequest>();
        public readonly Graph AreaNetwork = new Graph();
        private readonly MinHeap<ServiceRequest> urgentQueue = new MinHeap<ServiceRequest>(ComparePriority);
        private int nextNumber = 1001;

        private RequestManager()
        {
            BuildAreaNetwork();
            SeedSampleData();
        }

        // ---------------- Graph set-up ----------------
        private void BuildAreaNetwork()
        {
            AreaNetwork.AddEdge("Durban Central", "Berea", 4);
            AreaNetwork.AddEdge("Durban Central", "Umhlanga", 15);
            AreaNetwork.AddEdge("Durban Central", "Mobeni", 12);
            AreaNetwork.AddEdge("Durban Central", "Chatsworth", 14);
            AreaNetwork.AddEdge("Berea", "Westville", 11);
            AreaNetwork.AddEdge("Berea", "Pinetown", 14);
            AreaNetwork.AddEdge("Berea", "Phoenix", 16);
            AreaNetwork.AddEdge("Westville", "Pinetown", 8);
            AreaNetwork.AddEdge("Umhlanga", "Phoenix", 9);
            AreaNetwork.AddEdge("Mobeni", "Umlazi", 7);
            AreaNetwork.AddEdge("Mobeni", "Chatsworth", 6);
            AreaNetwork.AddEdge("Chatsworth", "Umlazi", 9);
            AreaNetwork.AddEdge("Chatsworth", "Pinetown", 17);
            AreaNetwork.AddEdge("Umlazi", "Amanzimtoti", 13);
        }

        public string ResolveArea(string location)
        {
            foreach (string area in AreaNetwork.Vertices)
                if (location.IndexOf(area, StringComparison.OrdinalIgnoreCase) >= 0) return area;
            return DefaultArea;
        }

        // ---------------- Creating requests ----------------
        /// <summary>Called by the Report Issues form when a citizen submits an issue.</summary>
        public ServiceRequest Submit(string location, string category, string description, string attachmentPath)
        {
            if (string.IsNullOrWhiteSpace(location)) throw new ArgumentException("Location is required.");
            if (string.IsNullOrWhiteSpace(category)) throw new ArgumentException("Category is required.");
            if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required.");
            return Register(location.Trim(), category.Trim(), description.Trim(), attachmentPath, DateTime.Now);
        }

        private ServiceRequest Register(string location, string category, string description,
                                        string attachmentPath, DateTime submittedOn)
        {
            ServiceRequest r = new ServiceRequest();
            r.Number = nextNumber++;
            r.Location = location;
            r.Category = category;
            r.Description = description;
            r.AttachmentPath = attachmentPath ?? string.Empty;
            r.SubmittedOn = submittedOn;
            r.Area = ResolveArea(location);
            r.Priority = CalculatePriority(category, description);
            r.SetStatus(RequestStatus.Submitted, submittedOn, "Request received");

            Requests.Add(r);
            ById.Insert(r.Number, r);
            ByDate.Insert(new DateKey(r.SubmittedOn, r.Number), r);
            ByLocation.Insert(location.ToLowerInvariant() + " #" + r.Number.ToString("D6"), r);
            urgentQueue.Insert(r);
            return r;
        }

        private static int CalculatePriority(string category, string description)
        {
            string[] emergencyWords = { "burst", "sewage", "leak", "fire", "danger", "exposed wire", "flood", "outage", "no water" };
            string text = (description ?? string.Empty).ToLowerInvariant();
            foreach (string w in emergencyWords)
                if (text.Contains(w)) return 1;

            switch (category)
            {
                case "Utilities": return 2;
                case "Roads": return 3;
                case "Sanitation": return 3;
                default: return 4;
            }
        }

        private static int ComparePriority(ServiceRequest a, ServiceRequest b)
        {
            int c = a.Priority.CompareTo(b.Priority);
            if (c != 0) return c;
            c = a.SubmittedOn.CompareTo(b.SubmittedOn);
            return c != 0 ? c : a.Number.CompareTo(b.Number);
        }

        // ---------------- Tracking ----------------
        /// <summary>Finds a request from text such as "SR-1003" or "1003" using the binary search tree.</summary>
        public ServiceRequest FindByInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            string text = input.Trim();
            if (text.StartsWith("SR-", StringComparison.OrdinalIgnoreCase)) text = text.Substring(3);
            int number;
            if (!int.TryParse(text, out number)) return null;
            ServiceRequest found;
            return ById.TryGetValue(number, out found) ? found : null;
        }

        public bool Advance(ServiceRequest r)
        {
            return AdvanceAt(r, DateTime.Now);
        }

        private bool AdvanceAt(ServiceRequest r, DateTime when)
        {
            if (r == null || r.Status == RequestStatus.Resolved) return false;
            RequestStatus next = (RequestStatus)((int)r.Status + 1);
            string note = next == RequestStatus.Assigned ? "Assigned to a field team"
                        : next == RequestStatus.InProgress ? "Work started on site"
                        : "Issue resolved and closed";
            r.SetStatus(next, when, note);
            return true;
        }

        /// <summary>Takes the most urgent request that is still waiting, using the min-heap, and assigns it.</summary>
        public ServiceRequest ProcessNextUrgent()
        {
            while (urgentQueue.Count > 0)
            {
                ServiceRequest r = urgentQueue.ExtractMin();
                if (r.Status != RequestStatus.Submitted) continue;   // already handled manually
                r.SetStatus(RequestStatus.Assigned, DateTime.Now, "Assigned as the most urgent waiting request");
                return r;
            }
            return null;
        }

        // ---------------- Views ----------------
        public List<ServiceRequest> GetView(ViewMode mode, RequestStatus? filter)
        {
            List<ServiceRequest> source;
            switch (mode)
            {
                case ViewMode.ByDate:
                    source = TreeUtil.InOrder(ByDate.Root);
                    break;
                case ViewMode.ByLocation:
                    source = TreeUtil.InOrder(ByLocation.Root);
                    break;
                case ViewMode.ByUrgency:
                    MinHeap<ServiceRequest> heap = new MinHeap<ServiceRequest>(ComparePriority);
                    foreach (ServiceRequest r in Requests) heap.Insert(r);
                    source = new List<ServiceRequest>();
                    while (heap.Count > 0) source.Add(heap.ExtractMin());
                    break;
                default:
                    source = TreeUtil.InOrder(ById.Root);
                    break;
            }

            if (!filter.HasValue) return source;
            List<ServiceRequest> filtered = new List<ServiceRequest>();
            foreach (ServiceRequest r in source)
                if (r.Status == filter.Value) filtered.Add(r);
            return filtered;
        }

        public static string DepartmentFor(string category)
        {
            switch (category)
            {
                case "Sanitation": return "Cleansing and Solid Waste";
                case "Roads": return "Roads and Transport";
                case "Utilities": return "Water and Electricity";
                default: return "General Services";
            }
        }

        /// <summary>Builds the Municipality - Department - Area - Request hierarchy (a general tree).</summary>
        public GeneralTree BuildCategoryTree()
        {
            GeneralTree tree = new GeneralTree("Municipality");
            foreach (ServiceRequest r in TreeUtil.InOrder(ById.Root))
            {
                string dept = DepartmentFor(r.Category);
                GeneralTreeNode deptNode = tree.Root.FindChild(dept) ?? tree.Root.AddChild(dept, null);
                GeneralTreeNode areaNode = deptNode.FindChild(r.Area) ?? deptNode.AddChild(r.Area, null);
                areaNode.AddChild(r.Id + " - " + r.Description + " [" + ServiceRequest.StatusText(r.Status) + "]", r);
            }
            return tree;
        }

        public int OpenRequestCount(string area)
        {
            int count = 0;
            foreach (ServiceRequest r in Requests)
                if (r.Status != RequestStatus.Resolved && string.Equals(r.Area, area, StringComparison.OrdinalIgnoreCase))
                    count++;
            return count;
        }

        // ---------------- Sample data ----------------
        private void SeedSampleData()
        {
            DateTime now = DateTime.Now;
            Seed("Jacobs Road, Chatsworth", "Roads", "Large pothole damaging vehicles", now.AddDays(-9), 3);
            Seed("12 Umlazi Rd, Umlazi", "Utilities", "Burst water pipe flooding the street", now.AddDays(-7), 2);
            Seed("Market Square, Pinetown", "Sanitation", "Illegal dumping near the market", now.AddDays(-6), 1);
            Seed("Essenwood Rd, Berea", "Utilities", "Street lights not working", now.AddDays(-5), 0);
            Seed("Kenneth Kaunda Rd, Westville", "Roads", "Faded road markings at intersection", now.AddDays(-4), 0);
            Seed("West Street, Durban Central", "Sanitation", "Overflowing refuse bins", now.AddDays(-4).AddHours(2), 2);
            Seed("Phoenix Industrial Park, Phoenix", "Utilities", "Power outage affecting several streets", now.AddDays(-3), 1);
            Seed("Umhlanga Rocks Dr, Umhlanga", "Roads", "Blocked storm drain", now.AddDays(-2), 0);
            Seed("Mobeni Heights, Mobeni", "Sanitation", "Sewage leak near homes", now.AddDays(-2).AddHours(3), 0);
            Seed("Amanzimtoti Main Rd, Amanzimtoti", "Utilities", "Low water pressure", now.AddDays(-1), 0);
            Seed("Smith Street, Durban Central", "Roads", "Broken traffic light", now.AddHours(-20), 0);
            Seed("Lighthouse Rd, Chatsworth", "Sanitation", "Missed refuse collection", now.AddHours(-3), 0);
        }

        private void Seed(string location, string category, string description, DateTime when, int advanceSteps)
        {
            ServiceRequest r = Register(location, category, description, string.Empty, when);
            for (int i = 0; i < advanceSteps; i++) AdvanceAt(r, when.AddHours(6 * (i + 1)));
        }
    }
}
