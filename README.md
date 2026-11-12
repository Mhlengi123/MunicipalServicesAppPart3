# Municipal Services Application (South Africa) - Full Functioning App

Student: Malusi Mhlengi Mathonsi (ST10399162)
Module: PoE - Municipal Services Application (Parts 1, 2 and 3 combined)
Language / framework: C# on .NET Framework 4.8, Windows Forms. No external libraries or NuGet packages are used.

The application has three features reachable from the main menu:

1. Report Issues (Part 1) - citizens report a problem and receive a tracking ID.
2. Local Events and Announcements (Part 2) - queue, stack, sorted dictionary, dictionary, sets and a search-based recommendation engine.
3. Service Request Status (Part 3) - tracks every reported issue using trees, a heap and a graph.

---------------------------------------------------------------------

## 1. How to compile and run

### Visual Studio 2019 / 2022
1. Extract the ZIP and double-click MunicipalServicesApp.csproj.
2. Make sure the ".NET desktop development" workload and the .NET Framework 4.8 targeting pack are installed.
3. Press F5 (or Ctrl+F5) to build and run.

### Alternative: classic project
1. Create a new "Windows Forms App (.NET Framework)" project targeting .NET Framework 4.8.
2. Delete the default Form1.cs and Program.cs.
3. Add every .cs file from this folder, including the DataStructures sub-folder (right-click project > Add > Existing Item).
4. Press F5.

### Command line
    msbuild MunicipalServicesApp.csproj /restore /p:Configuration=Release
The executable is created in bin\Release\net48\MunicipalServicesApp.exe

---------------------------------------------------------------------

## 2. File overview

| File | Purpose |
|------|---------|
| Program.cs | Entry point, starts MainMenuForm |
| Theme.cs | Shared colours, fonts and control helpers (consistent look) |
| MainMenuForm.cs | Main menu with the three features |
| ReportIssuesForm.cs | Part 1 - report an issue (now also creates a service request) |
| Issue.cs | Issue class and the List<Issue> store from Part 1 |
| Event.cs, EventsForm.cs | Part 2 - events and announcements |
| ServiceRequest.cs | Service request class, status enum and status history |
| RequestManager.cs | Owns all requests and keeps every data structure in step |
| ServiceRequestStatusForm.cs | Part 3 - Service Request Status page |
| DataStructures\BinaryNode.cs | Shared node plus pre/in/post/level-order traversals |
| DataStructures\BinarySearchTree.cs | Binary search tree |
| DataStructures\AVLTree.cs | AVL tree |
| DataStructures\RedBlackTree.cs | Red-Black tree |
| DataStructures\MinHeap.cs | Binary min-heap (priority queue) |
| DataStructures\GeneralTree.cs | Basic (n-ary) tree |
| DataStructures\Graph.cs | Weighted graph with BFS, DFS and minimum spanning tree |
| DataStructures\DateKey.cs | Composite (date, number) key for the AVL tree |

All data structures in the DataStructures folder were written from scratch (only List, Queue, Stack, Dictionary and HashSet from System.Collections.Generic are used as building blocks).

---------------------------------------------------------------------

## 3. How to use the software

### Main menu
Choose Report Issues, Local Events and Announcements or Service Request Status. Every page has a "Back to Main Menu" button.

### Report Issues
Enter a location, choose a category (Sanitation, Roads, Utilities), describe the issue, optionally attach a file and click Submit. A progress bar and encouraging messages show how complete the report is. After submitting you receive a tracking ID such as SR-1013. The new request immediately appears on the Service Request Status page.

Tip: if the location contains the name of a service area (for example "Main Road, Pinetown") the request is placed in that area. Otherwise it is placed in Durban Central.

### Local Events and Announcements (Part 2)
Browse events in date order, search by keyword, filter by category or date, add events, view the recently viewed stack, process the announcement queue and use the "Recommended for You" list, which is based on your most frequent searches.

### Service Request Status (Part 3)
The page opens with 12 sample requests already loaded so every feature can be demonstrated.

* Track a request: type an ID (SR-1003 or 1003) and click Track. The request is found with the binary search tree and the number of comparisons is shown.
* View by: change how the list is ordered. Each option uses a different data structure - Request ID (binary search tree), Date submitted (AVL tree), Location A-Z (Red-Black tree) and Urgency (min-heap).
* Status filter: show only Submitted, Assigned, In Progress or Resolved requests.
* Advance Status: moves the selected request to its next stage (Submitted > Assigned > In Progress > Resolved) and records it in the status history.
* Process Next Urgent (Heap): takes the most urgent waiting request from the min-heap and assigns it.
* Request Details tab: all details, a progress bar and the full status history.
* Department Tree tab: the general tree Municipality > Department > Area > Request.
* Binary Trees tab: choose the BST, AVL or Red-Black tree and a traversal (in-order, pre-order, post-order, level-order). Statistics such as height, rotations and black height are shown.
* Area Network tab: choose a starting area and run Breadth-First Search, Depth-First Search or Minimum Spanning Tree.

---------------------------------------------------------------------

## 4. Implementation report - data structures and their contribution

Every structure holds the same ServiceRequest objects, so a status change made through one view is visible in all of them. RequestManager.Register inserts each new request into the BST, AVL tree, Red-Black tree and heap in one place so they never get out of step.

### 4.1 Basic tree (general tree) - GeneralTree.cs
**What it is:** a tree in which each node has one parent and any number of children.
**Role in Service Request Status:** it models how the municipality is organised: Municipality > Department (Roads and Transport, Water and Electricity, Cleansing and Solid Waste) > Area > Request. It is rebuilt from the live requests whenever a status changes and shown in the Department Tree tab.
**Contribution:** staff and citizens can see at a glance which department and area a request belongs to and how many requests each area has.
**Example:** SR-1002 "Burst water pipe" appears under Municipality > Water and Electricity > Umlazi.
**Efficiency:** building the tree is O(n) for n requests.

### 4.2 Binary tree and traversals - BinaryNode.cs
**What it is:** every node has at most two children (left and right). The BST, AVL tree and Red-Black tree all use the same BinaryNode class.
**Role:** TreeUtil provides in-order, pre-order, post-order and level-order traversals plus height. In-order produces the sorted list shown in the grid. Pre-order, post-order and level-order can be selected in the Binary Trees tab to show how the shape of each tree differs.
**Example:** for the AVL tree level-order shows the root request first, then the next level, which makes the balanced shape visible.

### 4.3 Binary Search Tree - BinarySearchTree.cs
**What it is:** a binary tree in which every key in the left subtree is smaller than the node and every key in the right subtree is larger.
**Role:** keyed by the unique request number (1001, 1002, ...). The Track button uses it to find a request without scanning the whole list.
**Contribution:** direct tracking by ID, and an in-order traversal that returns requests sorted by ID.
**Example:** tracking SR-1003 visits SR-1001, SR-1002 and SR-1003, so 3 comparisons are shown on screen.
**Efficiency:** O(log n) on average, but O(n) in the worst case. Because request numbers are always issued in increasing order, this tree becomes a chain (height 12 for 12 requests) - the Binary Trees tab shows this on purpose. This weakness is the reason the AVL and Red-Black trees are used for the other orderings.

### 4.4 AVL tree - AVLTree.cs
**What it is:** a self-balancing binary search tree. After every insert the heights of the left and right subtrees of any node differ by at most 1. Four cases (left-left, right-right, left-right, right-left) are fixed with single or double rotations.
**Role:** keyed by (date submitted, request number) through DateKey. It keeps requests ordered by submission time and is used by the "Date submitted" view.
**Contribution:** oldest-first ordering stays fast as requests grow, and the number of rotations needed to stay balanced is shown on screen.
**Example:** the 12 sample requests give a height of 4 (the BST over the same data has height 12) after 8 rotations.
**Efficiency:** insert and search are O(log n) in every case.

### 4.5 Red-Black tree - RedBlackTree.cs
**What it is:** a balanced binary search tree in which every node is red or black, the root is black, a red node never has a red child and every path from the root to an empty link has the same number of black nodes. This implementation is the left-leaning variant: insertions use left rotations, right rotations and colour flips.
**Role:** keyed by location text plus request number, so requests can be listed alphabetically by location ("Location A-Z" view).
**Contribution:** groups requests from the same street or suburb next to each other, which helps field teams plan visits. Height, black height and number of red nodes are shown in the Binary Trees tab.
**Example:** the sample data gives height 4, black height 3 and 3 red nodes.
**Efficiency:** insert and search are O(log n); the height never exceeds 2 x log2(n + 1).
**Why both AVL and Red-Black:** the AVL tree is more strictly balanced (faster lookups), the Red-Black tree does fewer rotations on insert (faster updates). Requests are inserted far more often than searched by location, so the Red-Black tree suits that view.
**Note:** requests are never deleted (they are only resolved), so delete operations were not required and are not implemented for the trees.

### 4.6 Heap - MinHeap.cs
**What it is:** a complete binary tree stored in a list in which every parent is smaller than its children, so the smallest item is always at the top. Insert uses sift-up, extract uses sift-down. (PriorityQueue<T> only exists in .NET 6 or later, so the heap is implemented manually.)
**Role:** ordered by priority (1 Critical to 4 Low) and then by date. A request containing words such as "burst", "sewage", "leak" or "outage" is Critical; otherwise priority depends on the category.
**Contribution:** "Process Next Urgent" removes the most urgent waiting request in O(log n) and assigns it. The "Urgency" view sorts all requests by repeatedly extracting from a heap (heap sort).
**Example:** with the sample data the first request processed is SR-1009 (sewage leak), the oldest critical request that is still waiting.
**Efficiency:** insert and extract are O(log n); peeking at the most urgent item is O(1).

### 4.7 Graph - Graph.cs
**What it is:** a set of vertices connected by weighted edges, stored as an adjacency list. Here the vertices are 10 service areas (Durban Central, Berea, Umlazi, Chatsworth, Pinetown, Phoenix, Umhlanga, Westville, Amanzimtoti, Mobeni) and the 14 edges are road links with a distance in km.
**Role:** every request belongs to an area, so the graph links the requests to their geography.
**Contribution:** it lets the municipality ask which areas are near a problem and how to connect all areas cheaply.

### 4.8 Graph traversal - Graph.cs
* **Breadth-first search (queue):** visits areas by the number of road links from the start area. From Umlazi the order is Umlazi (0), Amanzimtoti, Chatsworth, Mobeni (1), Durban Central, Pinetown (2), and so on. Each area is listed with its open requests, so a supervisor can see the nearest areas with outstanding work first.
* **Depth-first search (recursion/stack):** follows one road as far as it goes before backtracking, which gives a possible crew route that visits every area once.
**Efficiency:** both are O(V + E).

### 4.9 Minimum spanning tree - Graph.cs
**What it is:** the set of V - 1 edges that connects every vertex with the smallest possible total weight. Kruskal's algorithm sorts all edges and adds the cheapest edge that does not form a cycle, using a union-find structure with path compression to detect cycles.
**Role:** shows the cheapest road network that still links every service area.
**Contribution:** useful when planning shared depots, crew coverage or infrastructure upgrades with the least total distance.
**Example:** the 14 roads are reduced to 9 roads with a total of 85 km: Durban Central-Berea 4, Mobeni-Chatsworth 6, Mobeni-Umlazi 7, Westville-Pinetown 8, Umhlanga-Phoenix 9, Berea-Westville 11, Durban Central-Mobeni 12, Umlazi-Amanzimtoti 13, Durban Central-Umhlanga 15.
**Efficiency:** O(E log E) for sorting the edges.

### 4.10 Part 1 and Part 2 structures
* List<Issue> stores every issue reported in Part 1.
* Part 2 uses Queue<Event> (announcement order), Stack<Event> (recently viewed), SortedDictionary<DateTime, List<Event>> (chronological order), Dictionary<string, List<Event>> (by category), HashSet<string> and HashSet<DateTime> (unique categories and dates) and Dictionary<string,int> searchFrequency (recommendations).

---------------------------------------------------------------------

## 5. Testing notes
The following were checked while building the application:
* The data structures were tested with a separate console program: all trees keep their ordering rules, the AVL tree stays balanced, the Red-Black tree keeps equal black height on every path (also with 2,000 random inserts), the heap returns items in sorted order, BFS and DFS reach all 10 areas and the minimum spanning tree has 9 edges and 85 km.
* All forms were opened and each tab on the Service Request Status page was displayed.
* Empty or invalid input (blank request ID, unknown ID, nothing selected, resolved request advanced again, empty urgent queue) shows a message box instead of crashing.
