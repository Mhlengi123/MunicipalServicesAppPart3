using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MunicipalServicesApp.DataStructures;

namespace MunicipalServicesApp
{
    public class ServiceRequestStatusForm : Form
    {
        private readonly RequestManager manager = RequestManager.Instance;
        private bool suppress;

        // top bar
        private TextBox txtTrack;
        private Label lblTrackResult;
        private ComboBox cmbView;
        private ComboBox cmbStatus;
        private DataGridView grid;
        private Label lblCount;

        // tabs
        private TabControl tabs;
        private RichTextBox rtbDetails;
        private ProgressBar progressStage;
        private Label lblStage;
        private ListBox lstHistory;
        private TreeView treeCategories;
        private ComboBox cmbTree;
        private ComboBox cmbTraversal;
        private ListBox lstTree;
        private Label lblTreeInfo;
        private ComboBox cmbArea;
        private ListBox lstGraph;
        private Label lblGraphInfo;

        public ServiceRequestStatusForm()
        {
            InitializeUi();
            RefreshAll(null);
            RunTreeAnalysis();
        }

        // =====================================================
        //  UI
        // =====================================================
        private void InitializeUi()
        {
            Theme.StyleForm(this, "Service Request Status");
            ClientSize = new Size(1100, 700);
            MinimumSize = new Size(1000, 660);

            GroupBox grpTop = new GroupBox();
            grpTop.Text = "Track and View Requests";
            grpTop.SetBounds(10, 5, 1080, 80);
            grpTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(grpTop);

            grpTop.Controls.Add(Theme.MakeLabel("Request ID:", 12, 28, 80, 24));
            txtTrack = new TextBox();
            txtTrack.SetBounds(95, 26, 120, 27);
            txtTrack.KeyDown += delegate (object s, KeyEventArgs k)
            {
                if (k.KeyCode == Keys.Enter) { k.SuppressKeyPress = true; BtnTrack_Click(s, EventArgs.Empty); }
            };
            grpTop.Controls.Add(txtTrack);
            grpTop.Controls.Add(Theme.MakeButton("Track", 225, 23, 80, 31, BtnTrack_Click));

            grpTop.Controls.Add(Theme.MakeLabel("View by:", 325, 28, 60, 24));
            cmbView = new ComboBox();
            cmbView.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbView.Items.AddRange(new object[]
            {
                "Request ID (Binary Search Tree)",
                "Date submitted (AVL Tree)",
                "Location A-Z (Red-Black Tree)",
                "Urgency (Min-Heap)"
            });
            cmbView.SelectedIndex = 0;
            cmbView.SetBounds(390, 26, 230, 27);
            cmbView.SelectedIndexChanged += delegate { if (!suppress) RefreshGrid(SelectedRequest()); };
            grpTop.Controls.Add(cmbView);

            grpTop.Controls.Add(Theme.MakeLabel("Status:", 635, 28, 50, 24));
            cmbStatus = new ComboBox();
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "All Statuses", "Submitted", "Assigned", "In Progress", "Resolved" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SetBounds(690, 26, 140, 27);
            cmbStatus.SelectedIndexChanged += delegate { if (!suppress) RefreshGrid(SelectedRequest()); };
            grpTop.Controls.Add(cmbStatus);

            lblTrackResult = new Label();
            lblTrackResult.SetBounds(12, 56, 1050, 20);
            lblTrackResult.ForeColor = Theme.Primary;
            lblTrackResult.Text = "Enter a request ID such as SR-1003 and click Track.";
            grpTop.Controls.Add(lblTrackResult);

            grid = new DataGridView();
            grid.SetBounds(10, 92, 1080, 225);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.Columns.Add("colId", "Request ID");
            grid.Columns.Add("colCategory", "Category");
            grid.Columns.Add("colLocation", "Location");
            grid.Columns.Add("colArea", "Area");
            grid.Columns.Add("colPriority", "Priority");
            grid.Columns.Add("colStatus", "Status");
            grid.Columns.Add("colSubmitted", "Submitted");
            grid.Columns[0].FillWeight = 10;
            grid.Columns[1].FillWeight = 12;
            grid.Columns[2].FillWeight = 28;
            grid.Columns[3].FillWeight = 14;
            grid.Columns[4].FillWeight = 11;
            grid.Columns[5].FillWeight = 11;
            grid.Columns[6].FillWeight = 14;
            grid.SelectionChanged += delegate { if (!suppress) ShowDetails(SelectedRequest()); };
            Controls.Add(grid);

            lblCount = new Label();
            lblCount.SetBounds(10, 320, 1080, 20);
            lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblCount.ForeColor = Color.DimGray;
            Controls.Add(lblCount);

            tabs = new TabControl();
            tabs.SetBounds(10, 342, 1080, 305);
            tabs.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(tabs);

            BuildDetailsTab();
            BuildCategoryTab();
            BuildTreeAnalysisTab();
            BuildGraphTab();

            Button btnAdvance = Theme.MakeButton("Advance Status", 10, 655, 160, 36, BtnAdvance_Click);
            Button btnUrgent = Theme.MakeButton("Process Next Urgent (Heap)", 180, 655, 220, 36, BtnUrgent_Click);
            Button btnBack = Theme.MakeButton("Back to Main Menu", 930, 655, 160, 36, delegate { Close(); });
            btnAdvance.Anchor = btnUrgent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(btnAdvance);
            Controls.Add(btnUrgent);
            Controls.Add(btnBack);
        }

        private void BuildDetailsTab()
        {
            TabPage page = new TabPage("Request Details");
            page.BackColor = Color.White;
            page.Size = tabs.DisplayRectangle.Size;   // size the page first so anchored controls keep their positions

            rtbDetails = new RichTextBox();
            rtbDetails.SetBounds(8, 8, 560, 200);
            rtbDetails.ReadOnly = true;
            rtbDetails.BorderStyle = BorderStyle.None;
            rtbDetails.BackColor = Color.White;
            rtbDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            page.Controls.Add(rtbDetails);

            lblStage = new Label();
            lblStage.SetBounds(8, 215, 560, 22);
            lblStage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            page.Controls.Add(lblStage);

            progressStage = new ProgressBar();
            progressStage.SetBounds(8, 240, 560, 22);
            progressStage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            page.Controls.Add(progressStage);

            Label hist = Theme.MakeLabel("Status history:", 590, 8, 200, 22);
            page.Controls.Add(hist);
            lstHistory = new ListBox();
            lstHistory.SetBounds(590, 32, 470, 230);
            lstHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstHistory.HorizontalScrollbar = true;
            page.Controls.Add(lstHistory);

            tabs.TabPages.Add(page);
        }

        private void BuildCategoryTab()
        {
            TabPage page = new TabPage("Department Tree (General Tree)");
            page.BackColor = Color.White;
            page.Size = tabs.DisplayRectangle.Size;   // size the page first so anchored controls keep their positions
            treeCategories = new TreeView();
            treeCategories.Dock = DockStyle.Fill;
            page.Controls.Add(treeCategories);
            tabs.TabPages.Add(page);
        }

        private void BuildTreeAnalysisTab()
        {
            TabPage page = new TabPage("Binary Trees (BST / AVL / Red-Black)");
            page.BackColor = Color.White;
            page.Size = tabs.DisplayRectangle.Size;   // size the page first so anchored controls keep their positions

            page.Controls.Add(Theme.MakeLabel("Tree:", 8, 10, 40, 24));
            cmbTree = new ComboBox();
            cmbTree.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTree.Items.AddRange(new object[]
            {
                "Binary Search Tree (by request ID)",
                "AVL Tree (by date submitted)",
                "Red-Black Tree (by location)"
            });
            cmbTree.SelectedIndex = 0;
            cmbTree.SetBounds(50, 8, 280, 27);
            page.Controls.Add(cmbTree);

            page.Controls.Add(Theme.MakeLabel("Traversal:", 345, 10, 70, 24));
            cmbTraversal = new ComboBox();
            cmbTraversal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTraversal.Items.AddRange(new object[] { "In-order", "Pre-order", "Post-order", "Level-order" });
            cmbTraversal.SelectedIndex = 0;
            cmbTraversal.SetBounds(420, 8, 130, 27);
            page.Controls.Add(cmbTraversal);

            page.Controls.Add(Theme.MakeButton("Show Traversal", 565, 5, 140, 31, delegate { RunTreeAnalysis(); }));

            lblTreeInfo = new Label();
            lblTreeInfo.SetBounds(8, 40, 1050, 22);
            lblTreeInfo.ForeColor = Theme.Primary;
            lblTreeInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            page.Controls.Add(lblTreeInfo);

            lstTree = new ListBox();
            lstTree.SetBounds(8, 66, 1052, 195);
            lstTree.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstTree.HorizontalScrollbar = true;
            page.Controls.Add(lstTree);

            tabs.TabPages.Add(page);
        }

        private void BuildGraphTab()
        {
            TabPage page = new TabPage("Area Network (Graph)");
            page.BackColor = Color.White;
            page.Size = tabs.DisplayRectangle.Size;   // size the page first so anchored controls keep their positions

            page.Controls.Add(Theme.MakeLabel("Start area:", 8, 10, 80, 24));
            cmbArea = new ComboBox();
            cmbArea.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (string v in manager.AreaNetwork.Vertices) cmbArea.Items.Add(v);
            int idx = cmbArea.FindStringExact("Umlazi");
            cmbArea.SelectedIndex = idx >= 0 ? idx : 0;
            cmbArea.SetBounds(90, 8, 170, 27);
            page.Controls.Add(cmbArea);

            page.Controls.Add(Theme.MakeButton("Breadth-First Search", 275, 5, 170, 31, BtnBfs_Click));
            page.Controls.Add(Theme.MakeButton("Depth-First Search", 455, 5, 160, 31, BtnDfs_Click));
            page.Controls.Add(Theme.MakeButton("Minimum Spanning Tree", 625, 5, 190, 31, BtnMst_Click));

            lblGraphInfo = new Label();
            lblGraphInfo.SetBounds(8, 40, 1050, 22);
            lblGraphInfo.ForeColor = Theme.Primary;
            lblGraphInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblGraphInfo.Text = manager.AreaNetwork.VertexCount + " service areas linked by " +
                                manager.AreaNetwork.EdgeCount + " roads. Choose an area and an algorithm.";
            page.Controls.Add(lblGraphInfo);

            lstGraph = new ListBox();
            lstGraph.SetBounds(8, 66, 1052, 195);
            lstGraph.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstGraph.HorizontalScrollbar = true;
            page.Controls.Add(lstGraph);

            tabs.TabPages.Add(page);
        }

        // =====================================================
        //  Grid and details
        // =====================================================
        private ServiceRequest SelectedRequest()
        {
            if (grid.SelectedRows.Count == 0) return null;
            return grid.SelectedRows[0].Tag as ServiceRequest;
        }

        private RequestStatus? CurrentFilter()
        {
            if (cmbStatus.SelectedIndex <= 0) return null;
            return (RequestStatus)(cmbStatus.SelectedIndex - 1);
        }

        private void RefreshAll(ServiceRequest keep)
        {
            RefreshGrid(keep);
            RefreshCategoryTree();
        }

        private void RefreshGrid(ServiceRequest keep)
        {
            try
            {
                List<ServiceRequest> list = manager.GetView((ViewMode)cmbView.SelectedIndex, CurrentFilter());

                suppress = true;
                grid.Rows.Clear();
                int selectIndex = -1;
                foreach (ServiceRequest r in list)
                {
                    int i = grid.Rows.Add(r.Id, r.Category, r.Location, r.Area, r.PriorityLabel,
                        ServiceRequest.StatusText(r.Status), r.SubmittedOn.ToString("dd MMM yyyy HH:mm"));
                    grid.Rows[i].Tag = r;
                    grid.Rows[i].Cells[5].Style.BackColor = StatusColour(r.Status);
                    if (keep != null && r == keep) selectIndex = i;
                }
                grid.ClearSelection();
                suppress = false;

                lblCount.Text = "Showing " + list.Count + " of " + manager.Requests.Count + " service requests.";

                if (selectIndex >= 0)
                {
                    grid.Rows[selectIndex].Selected = true;
                    grid.CurrentCell = grid.Rows[selectIndex].Cells[0];
                }
                ShowDetails(selectIndex >= 0 ? keep : null);
            }
            catch (Exception ex)
            {
                suppress = false;
                MessageBox.Show("Could not display the requests: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static Color StatusColour(RequestStatus s)
        {
            switch (s)
            {
                case RequestStatus.Resolved: return Color.FromArgb(198, 239, 206);
                case RequestStatus.InProgress: return Color.FromArgb(255, 235, 156);
                case RequestStatus.Assigned: return Color.FromArgb(189, 215, 238);
                default: return Color.White;
            }
        }

        private void ShowDetails(ServiceRequest r)
        {
            lstHistory.Items.Clear();
            if (r == null)
            {
                rtbDetails.Text = "Select a request in the list, or track one by its ID, to see its details.";
                progressStage.Value = 0;
                lblStage.Text = string.Empty;
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(r.Id + "  -  " + ServiceRequest.StatusText(r.Status));
            sb.AppendLine();
            sb.AppendLine("Category:    " + r.Category + "  (" + RequestManager.DepartmentFor(r.Category) + ")");
            sb.AppendLine("Location:    " + r.Location);
            sb.AppendLine("Area:        " + r.Area);
            sb.AppendLine("Priority:    " + r.PriorityLabel);
            sb.AppendLine("Submitted:   " + r.SubmittedOn.ToString("dd MMM yyyy HH:mm"));
            sb.AppendLine("Attachment:  " + (string.IsNullOrEmpty(r.AttachmentPath) ? "None" : r.AttachmentPath));
            sb.AppendLine();
            sb.AppendLine("Description: " + r.Description);
            rtbDetails.Text = sb.ToString();

            int stage = (int)r.Status + 1;
            progressStage.Value = stage * 25;
            lblStage.Text = "Progress: stage " + stage + " of 4 (Submitted > Assigned > In Progress > Resolved)";

            foreach (StatusChange c in r.History)
                lstHistory.Items.Add(c.When.ToString("dd MMM yyyy HH:mm") + "  -  " +
                                     ServiceRequest.StatusText(c.Status) + "  -  " + c.Note);
        }

        private void RefreshCategoryTree()
        {
            treeCategories.BeginUpdate();
            treeCategories.Nodes.Clear();
            GeneralTree tree = manager.BuildCategoryTree();
            AddTreeNodes(treeCategories.Nodes, tree.Root);
            treeCategories.ExpandAll();
            treeCategories.EndUpdate();
        }

        private void AddTreeNodes(TreeNodeCollection parent, GeneralTreeNode node)
        {
            TreeNode tn = parent.Add(node.Label);
            foreach (GeneralTreeNode child in node.Children) AddTreeNodes(tn.Nodes, child);
        }

        private void SelectRequest(ServiceRequest r)
        {
            suppress = true;
            cmbStatus.SelectedIndex = 0;      // make sure the request is not filtered out
            suppress = false;
            RefreshGrid(r);
            tabs.SelectedIndex = 0;
        }

        // =====================================================
        //  Buttons
        // =====================================================
        private void BtnTrack_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTrack.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Please enter a request ID, for example SR-1003.", "Missing information",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTrack.Focus();
                    return;
                }

                ServiceRequest r = manager.FindByInput(txtTrack.Text);
                if (r == null)
                {
                    lblTrackResult.Text = "No request found for \"" + txtTrack.Text.Trim() + "\".";
                    MessageBox.Show("No service request was found with that ID.\nUse the format SR-1001 or just 1001.",
                        "Request not found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                lblTrackResult.Text = "Found " + r.Id + " (" + ServiceRequest.StatusText(r.Status) + ") using the binary search tree in " +
                                      manager.ById.LastSearchSteps + " comparison(s). Tree height: " + manager.ById.Height + ".";
                SelectRequest(r);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tracking failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdvance_Click(object sender, EventArgs e)
        {
            try
            {
                ServiceRequest r = SelectedRequest();
                if (r == null)
                {
                    MessageBox.Show("Select a request first.", "No request selected",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!manager.Advance(r))
                {
                    MessageBox.Show(r.Id + " is already resolved.", "Nothing to update",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                RefreshAll(r);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the status: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUrgent_Click(object sender, EventArgs e)
        {
            try
            {
                ServiceRequest r = manager.ProcessNextUrgent();
                if (r == null)
                {
                    MessageBox.Show("There are no waiting requests left to assign.", "Urgent queue empty",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                MessageBox.Show("Most urgent waiting request (taken from the min-heap):\n\n" + r.Id + " - " + r.Category +
                                "\n" + r.Location + "\nPriority: " + r.PriorityLabel + "\n\nIt has been assigned to a field team.",
                    "Next urgent request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SelectRequest(r);
                RefreshCategoryTree();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not process the queue: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================
        //  Binary tree tab
        // =====================================================
        private void RunTreeAnalysis()
        {
            try
            {
                int mode = cmbTraversal.SelectedIndex;
                List<ServiceRequest> items;
                string info;

                switch (cmbTree.SelectedIndex)
                {
                    case 1:
                        items = Traverse(manager.ByDate.Root, mode);
                        info = "AVL tree keyed by date submitted  |  Nodes: " + manager.ByDate.Count + "  |  Height: " +
                               manager.ByDate.Height + "  |  Rotations used to stay balanced: " + manager.ByDate.Rotations;
                        break;
                    case 2:
                        items = Traverse(manager.ByLocation.Root, mode);
                        info = "Red-Black tree keyed by location  |  Nodes: " + manager.ByLocation.Count + "  |  Height: " +
                               manager.ByLocation.Height + "  |  Black height: " + manager.ByLocation.BlackHeight() +
                               "  |  Red nodes: " + manager.ByLocation.RedNodeCount();
                        break;
                    default:
                        items = Traverse(manager.ById.Root, mode);
                        info = "Binary search tree keyed by request ID  |  Nodes: " + manager.ById.Count + "  |  Height: " +
                               manager.ById.Height + "  (IDs arrive in increasing order, so this unbalanced tree becomes a chain)";
                        break;
                }

                lblTreeInfo.Text = info;
                lstTree.Items.Clear();
                int n = 1;
                foreach (ServiceRequest r in items)
                    lstTree.Items.Add(n++ + ".  " + r.Id + "  |  " + r.Category + "  |  " + r.Location + "  |  " +
                                      r.SubmittedOn.ToString("dd MMM yyyy HH:mm") + "  |  " + ServiceRequest.StatusText(r.Status));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not show the tree: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static List<ServiceRequest> Traverse<TKey>(BinaryNode<TKey, ServiceRequest> root, int mode)
        {
            switch (mode)
            {
                case 1: return TreeUtil.PreOrder(root);
                case 2: return TreeUtil.PostOrder(root);
                case 3: return TreeUtil.LevelOrder(root);
                default: return TreeUtil.InOrder(root);
            }
        }

        // =====================================================
        //  Graph tab
        // =====================================================
        private string StartArea()
        {
            return cmbArea.SelectedItem == null ? RequestManager.DefaultArea : cmbArea.SelectedItem.ToString();
        }

        private void BtnBfs_Click(object sender, EventArgs e)
        {
            try
            {
                string start = StartArea();
                List<KeyValuePair<string, int>> order = manager.AreaNetwork.BreadthFirst(start);
                lstGraph.Items.Clear();
                int open = 0;
                foreach (KeyValuePair<string, int> v in order)
                {
                    int count = manager.OpenRequestCount(v.Key);
                    open += count;
                    lstGraph.Items.Add("Road links from " + start + ": " + v.Value + "   -   " + v.Key + "   -   " +
                                       count + " open request(s)");
                }
                lblGraphInfo.Text = "Breadth-first search from " + start + ": nearest areas first. " +
                                    order.Count + " areas reached, " + open + " open requests in total.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDfs_Click(object sender, EventArgs e)
        {
            try
            {
                string start = StartArea();
                List<string> order = manager.AreaNetwork.DepthFirst(start);
                lstGraph.Items.Clear();
                int step = 1;
                foreach (string v in order)
                    lstGraph.Items.Add("Stop " + step++ + ":   " + v + "   -   " + manager.OpenRequestCount(v) + " open request(s)");
                lblGraphInfo.Text = "Depth-first search from " + start + ": follows one road as far as possible before backtracking (a possible crew route).";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMst_Click(object sender, EventArgs e)
        {
            try
            {
                double total;
                List<GraphEdge> tree = manager.AreaNetwork.MinimumSpanningTree(out total);
                lstGraph.Items.Clear();
                foreach (GraphEdge edge in tree)
                    lstGraph.Items.Add(edge.From + "  <->  " + edge.To + "   :   " + edge.Weight + " km");
                lblGraphInfo.Text = "Minimum spanning tree (Kruskal): " + tree.Count + " roads connect all " +
                                    manager.AreaNetwork.VertexCount + " areas using the least total distance: " + total + " km.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not build the spanning tree: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
