using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public class EventsForm : Form
    {
        // ---------------- Data structures ----------------
        // Queue (FIFO): events in the order they were added
        private readonly Queue<Event> upcomingEvents = new Queue<Event>();
        // Stack (LIFO): recently viewed events
        private readonly Stack<Event> recentlyViewed = new Stack<Event>();
        // SortedDictionary: events automatically ordered chronologically by date
        private readonly SortedDictionary<DateTime, List<Event>> eventsByDate = new SortedDictionary<DateTime, List<Event>>();
        // Dictionary: events grouped by category
        private readonly Dictionary<string, List<Event>> eventsByCategory =
            new Dictionary<string, List<Event>>(StringComparer.OrdinalIgnoreCase);
        // HashSets: unique categories and unique dates
        private readonly HashSet<string> categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<DateTime> datesWithEvents = new HashSet<DateTime>();
        // Recommendation engine: search term -> number of times searched
        private readonly Dictionary<string, int> searchFrequency =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private int nextId = 1;
        private int totalEvents = 0;
        private bool suppressEvents = false;

        // ---------------- Controls ----------------
        private TextBox txtSearch;
        private ComboBox cmbFilter;
        private CheckBox chkDate;
        private DateTimePicker dtpFilter;
        private DataGridView grid;
        private Label lblDetails;
        private Label lblStatus;
        private Label lblTopTerms;
        private ListBox lstRecommended;
        private TextBox txtTitle;
        private DateTimePicker dtpDate;
        private ComboBox cmbCategory;
        private TextBox txtLocation;
        private TextBox txtDescription;

        public EventsForm()
        {
            InitializeUi();
            SeedSampleEvents();
            RefreshCategoryLists();
            ApplyFilters();
            ShowRecommendations();
            UpdateCounters();
        }

        // =====================================================
        //  UI construction (done in code so no Designer files are needed)
        // =====================================================
        private void InitializeUi()
        {
            Theme.StyleForm(this, "Local Events and Announcements");
            ClientSize = new Size(1080, 690);
            MinimumSize = new Size(1000, 640);

            // ----- Search & filter -----
            GroupBox grpSearch = new GroupBox();
            grpSearch.Text = "Search && Filter";
            grpSearch.SetBounds(10, 5, 1060, 75);
            grpSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(grpSearch);

            grpSearch.Controls.Add(Theme.MakeLabel("Keyword:", 12, 32, 65, 24));
            txtSearch = new TextBox();
            txtSearch.SetBounds(80, 30, 200, 27);
            txtSearch.KeyDown += delegate (object s, KeyEventArgs k)
            {
                if (k.KeyCode == Keys.Enter) { k.SuppressKeyPress = true; BtnSearch_Click(s, EventArgs.Empty); }
            };
            grpSearch.Controls.Add(txtSearch);

            grpSearch.Controls.Add(Theme.MakeButton("Search", 290, 27, 90, 30, BtnSearch_Click));

            grpSearch.Controls.Add(Theme.MakeLabel("Category:", 395, 32, 70, 24));
            cmbFilter = new ComboBox();
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.SetBounds(470, 30, 170, 27);
            cmbFilter.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;
            grpSearch.Controls.Add(cmbFilter);

            chkDate = new CheckBox();
            chkDate.Text = "On date:";
            chkDate.AutoSize = true;
            chkDate.Location = new Point(655, 33);
            chkDate.CheckedChanged += delegate { if (!suppressEvents) ApplyFilters(); };
            grpSearch.Controls.Add(chkDate);

            dtpFilter = new DateTimePicker();
            dtpFilter.Format = DateTimePickerFormat.Short;
            dtpFilter.SetBounds(745, 30, 120, 27);
            dtpFilter.ValueChanged += delegate { if (!suppressEvents && chkDate.Checked) ApplyFilters(); };
            grpSearch.Controls.Add(dtpFilter);

            grpSearch.Controls.Add(Theme.MakeButton("Clear Filters", 880, 27, 120, 30, BtnClear_Click));

            // ----- Events grid -----
            grid = new DataGridView();
            grid.SetBounds(10, 90, 1060, 240);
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
            grid.Columns.Add("colTitle", "Title");
            grid.Columns.Add("colDate", "Date");
            grid.Columns.Add("colCategory", "Category");
            grid.Columns.Add("colLocation", "Location");
            grid.Columns[0].FillWeight = 40;
            grid.Columns[1].FillWeight = 15;
            grid.Columns[2].FillWeight = 20;
            grid.Columns[3].FillWeight = 25;
            grid.SelectionChanged += Grid_SelectionChanged;
            Controls.Add(grid);

            lblDetails = new Label();
            lblDetails.SetBounds(10, 335, 1060, 52);
            lblDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblDetails.BorderStyle = BorderStyle.FixedSingle;
            lblDetails.BackColor = Color.White;
            lblDetails.AutoEllipsis = true;
            lblDetails.Text = "Select an event to see its details.";
            Controls.Add(lblDetails);

            // ----- Add event -----
            GroupBox grpAdd = new GroupBox();
            grpAdd.Text = "Add New Event";
            grpAdd.SetBounds(10, 395, 520, 285);
            grpAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(grpAdd);

            grpAdd.Controls.Add(Theme.MakeLabel("Title:", 15, 28, 90, 24));
            txtTitle = new TextBox();
            txtTitle.SetBounds(110, 26, 390, 27);
            grpAdd.Controls.Add(txtTitle);

            grpAdd.Controls.Add(Theme.MakeLabel("Date:", 15, 62, 90, 24));
            dtpDate = new DateTimePicker();
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.MinDate = DateTime.Today;
            dtpDate.SetBounds(110, 60, 150, 27);
            grpAdd.Controls.Add(dtpDate);

            grpAdd.Controls.Add(Theme.MakeLabel("Category:", 15, 96, 90, 24));
            cmbCategory = new ComboBox();
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDown; // editable: type a new category or pick one
            cmbCategory.SetBounds(110, 94, 250, 27);
            grpAdd.Controls.Add(cmbCategory);

            grpAdd.Controls.Add(Theme.MakeLabel("Location:", 15, 130, 90, 24));
            txtLocation = new TextBox();
            txtLocation.SetBounds(110, 128, 390, 27);
            grpAdd.Controls.Add(txtLocation);

            grpAdd.Controls.Add(Theme.MakeLabel("Description:", 15, 164, 90, 24));
            txtDescription = new TextBox();
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.SetBounds(110, 162, 390, 70);
            grpAdd.Controls.Add(txtDescription);

            grpAdd.Controls.Add(Theme.MakeButton("Add Event", 110, 240, 140, 34, BtnAdd_Click));

            // ----- Recommendations -----
            GroupBox grpRec = new GroupBox();
            grpRec.Text = "Recommended for You";
            grpRec.SetBounds(540, 395, 530, 190);
            grpRec.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(grpRec);

            lblTopTerms = Theme.MakeLabel("", 10, 22, 510, 20);
            lblTopTerms.ForeColor = Theme.Primary;
            grpRec.Controls.Add(lblTopTerms);

            lstRecommended = new ListBox();
            lstRecommended.SetBounds(10, 46, 510, 100);
            lstRecommended.HorizontalScrollbar = true;
            lstRecommended.DoubleClick += LstRecommended_DoubleClick;
            grpRec.Controls.Add(lstRecommended);

            grpRec.Controls.Add(Theme.MakeButton("Get Recommendations", 10, 152, 180, 30,
                delegate { ShowRecommendations(); }));
            Label hint = Theme.MakeLabel("Double-click a recommendation to view it", 200, 152, 320, 30);
            hint.ForeColor = Color.DimGray;
            grpRec.Controls.Add(hint);

            // ----- Action buttons -----
            Button btnHistory = Theme.MakeButton("View Recently Viewed", 540, 595, 170, 34, BtnHistory_Click);
            Button btnQueue = Theme.MakeButton("Next Announcement", 720, 595, 170, 34, BtnNextQueue_Click);
            Button btnBack = Theme.MakeButton("Back to Main Menu", 900, 595, 170, 34, delegate { Close(); });
            btnHistory.Anchor = btnQueue.Anchor = btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(btnHistory);
            Controls.Add(btnQueue);
            Controls.Add(btnBack);

            lblStatus = new Label();
            lblStatus.SetBounds(540, 636, 530, 44);
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblStatus.ForeColor = Color.DimGray;
            Controls.Add(lblStatus);
        }

        // =====================================================
        //  Data handling
        // =====================================================
        private void SeedSampleEvents()
        {
            DateTime t = DateTime.Today;
            AddEventToStructures(MakeEvent("Water Maintenance Notice - Umlazi", t.AddDays(2), "Infrastructure",
                "Umlazi Municipal Depot", "Planned water interruption between 08:00 and 14:00 for pipe repairs."));
            AddEventToStructures(MakeEvent("Community Clean-Up Day", t.AddDays(5), "Community",
                "Mitchell Park", "Bring gloves and a friend. Refuse bags are provided by the municipality."));
            AddEventToStructures(MakeEvent("Public Safety Awareness Workshop", t.AddDays(7), "Public Safety",
                "Durban City Hall", "Learn how to report crime, use emergency numbers and secure your home."));
            AddEventToStructures(MakeEvent("Load Shedding Schedule Briefing", t.AddDays(3), "Infrastructure",
                "Online (Municipal website)", "Updated load shedding schedules and electricity saving tips."));
            AddEventToStructures(MakeEvent("Youth Skills Expo", t.AddDays(10), "Community",
                "Moses Mabhida Stadium", "Career guidance, bursary information and skills workshops for young people."));
            AddEventToStructures(MakeEvent("Ward Committee Meeting", t.AddDays(5), "Governance",
                "Ward 12 Community Hall", "Open meeting - residents can raise service delivery concerns."));
            AddEventToStructures(MakeEvent("Road Resurfacing: Umgeni Road", t.AddDays(12), "Infrastructure",
                "Umgeni Road", "Expect lane closures and delays. Use alternative routes during work hours."));
            AddEventToStructures(MakeEvent("Neighbourhood Watch Training", t.AddDays(14), "Public Safety",
                "Berea Community Centre", "Training for new neighbourhood watch volunteers."));
        }

        private Event MakeEvent(string title, DateTime date, string category, string location, string description)
        {
            Event e = new Event();
            e.Title = title;
            e.Date = date.Date;
            e.Category = category;
            e.Location = location;
            e.Description = description;
            return e;
        }

        /// <summary>Adds an event to the Queue, SortedDictionary, Dictionary and both HashSets.</summary>
        private void AddEventToStructures(Event ev)
        {
            ev.ID = nextId++;
            DateTime day = ev.Date.Date;

            upcomingEvents.Enqueue(ev);                       // Queue (FIFO)

            List<Event> dayList;                              // SortedDictionary by date
            if (!eventsByDate.TryGetValue(day, out dayList))
            {
                dayList = new List<Event>();
                eventsByDate[day] = dayList;
            }
            dayList.Add(ev);

            List<Event> catList;                              // Dictionary by category
            if (!eventsByCategory.TryGetValue(ev.Category, out catList))
            {
                catList = new List<Event>();
                eventsByCategory[ev.Category] = catList;
            }
            catList.Add(ev);

            categories.Add(ev.Category);                      // HashSet: duplicates ignored
            datesWithEvents.Add(day);                         // HashSet: unique dates
            totalEvents++;
        }

        private static bool Matches(Event e, string term)
        {
            StringComparison cmp = StringComparison.OrdinalIgnoreCase;
            return (e.Title != null && e.Title.IndexOf(term, cmp) >= 0)
                || (e.Category != null && e.Category.IndexOf(term, cmp) >= 0)
                || (e.Location != null && e.Location.IndexOf(term, cmp) >= 0)
                || (e.Description != null && e.Description.IndexOf(term, cmp) >= 0);
        }

        private void RecordSearch(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return;
            term = term.Trim().ToLowerInvariant();
            int count;
            searchFrequency.TryGetValue(term, out count);
            searchFrequency[term] = count + 1;
        }

        // =====================================================
        //  Display / filtering
        // =====================================================
        private void RefreshCategoryLists()
        {
            suppressEvents = true;
            try
            {
                List<string> sorted = new List<string>(categories);
                sorted.Sort(StringComparer.OrdinalIgnoreCase);

                string previousFilter = cmbFilter.SelectedIndex > 0 ? cmbFilter.SelectedItem.ToString() : null;
                string typedCategory = cmbCategory.Text;

                cmbFilter.Items.Clear();
                cmbFilter.Items.Add("All Categories");
                cmbCategory.Items.Clear();
                foreach (string c in sorted)
                {
                    cmbFilter.Items.Add(c);
                    cmbCategory.Items.Add(c);
                }

                int idx = previousFilter == null ? 0 : cmbFilter.FindStringExact(previousFilter);
                cmbFilter.SelectedIndex = idx >= 0 ? idx : 0;
                cmbCategory.Text = typedCategory;
            }
            finally
            {
                suppressEvents = false;
            }
        }

        private void ApplyFilters()
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                string category = cmbFilter.SelectedIndex > 0 ? cmbFilter.SelectedItem.ToString() : null;

                HashSet<int> allowedIds = null;
                if (category != null)
                {
                    allowedIds = new HashSet<int>();
                    List<Event> inCat;
                    if (eventsByCategory.TryGetValue(category, out inCat))
                        foreach (Event e in inCat) allowedIds.Add(e.ID);
                }

                bool useDate = chkDate.Checked;
                DateTime filterDate = dtpFilter.Value.Date;

                suppressEvents = true;
                grid.Rows.Clear();
                int shown = 0;

                // SortedDictionary enumerates in chronological order automatically
                foreach (KeyValuePair<DateTime, List<Event>> pair in eventsByDate)
                {
                    if (useDate && pair.Key != filterDate) continue;
                    foreach (Event e in pair.Value)
                    {
                        if (allowedIds != null && !allowedIds.Contains(e.ID)) continue;
                        if (keyword.Length > 0 && !Matches(e, keyword)) continue;

                        int row = grid.Rows.Add(e.Title, e.Date.ToString("dd MMM yyyy"), e.Category, e.Location);
                        grid.Rows[row].Tag = e;
                        shown++;
                    }
                }
                grid.ClearSelection();
                suppressEvents = false;

                lblDetails.Text = shown == 0
                    ? "No events match your search. Try a different keyword, category or date."
                    : "Select an event to see its details.";
                UpdateCounters(shown);
            }
            catch (Exception ex)
            {
                suppressEvents = false;
                MessageBox.Show("Could not update the event list: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCounters(int shown = -1)
        {
            string showing = shown >= 0 ? "Showing " + shown + " of " + totalEvents + " events.  " : "";
            lblStatus.Text = showing + "Queue: " + upcomingEvents.Count + " pending  |  History: " +
                             recentlyViewed.Count + "  |  Categories: " + categories.Count +
                             "  |  Dates with events: " + datesWithEvents.Count;
        }

        private int CurrentShownCount()
        {
            return grid.Rows.Count;
        }

        private void ViewEvent(Event e)
        {
            lblDetails.Text = e.Title + "  |  " + e.Date.ToString("dd MMM yyyy") + "  |  " + e.Category +
                              "  |  " + e.Location + "  -  " + e.Description;
            if (recentlyViewed.Count == 0 || recentlyViewed.Peek().ID != e.ID)
                recentlyViewed.Push(e);                        // Stack push
            UpdateCounters(CurrentShownCount());
        }

        // =====================================================
        //  Recommendation engine
        // =====================================================
        private void ShowRecommendations()
        {
            try
            {
                lstRecommended.Items.Clear();

                if (searchFrequency.Count == 0)
                {
                    lblTopTerms.Text = "No search history yet.";
                    lstRecommended.Items.Add("Search for a keyword or pick a category to get recommendations.");
                    return;
                }

                // Sort searchFrequency by value (descending); ties broken alphabetically
                List<KeyValuePair<string, int>> ranked = new List<KeyValuePair<string, int>>(searchFrequency);
                ranked.Sort(delegate (KeyValuePair<string, int> a, KeyValuePair<string, int> b)
                {
                    int c = b.Value.CompareTo(a.Value);
                    return c != 0 ? c : string.Compare(a.Key, b.Key, StringComparison.OrdinalIgnoreCase);
                });

                int take = Math.Min(3, ranked.Count);
                List<string> summary = new List<string>();
                HashSet<int> alreadyListed = new HashSet<int>();

                for (int i = 0; i < take; i++)
                {
                    string term = ranked[i].Key;
                    summary.Add("\"" + term + "\" x" + ranked[i].Value);

                    foreach (KeyValuePair<DateTime, List<Event>> pair in eventsByDate)
                        foreach (Event e in pair.Value)
                            if (Matches(e, term) && alreadyListed.Add(e.ID))
                                lstRecommended.Items.Add(new RecommendationItem(e, term));
                }

                lblTopTerms.Text = "Your top searches: " + string.Join(", ", summary.ToArray());
                if (lstRecommended.Items.Count == 0)
                    lstRecommended.Items.Add("No events currently match your top searches.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not generate recommendations: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class RecommendationItem
        {
            public readonly Event Event;
            private readonly string term;
            public RecommendationItem(Event e, string matchedTerm) { Event = e; term = matchedTerm; }
            public override string ToString()
            {
                return Event.Date.ToString("dd MMM") + " - " + Event.Title + "  [" + Event.Category +
                       "]  (matches \"" + term + "\")";
            }
        }

        // =====================================================
        //  Event handlers
        // =====================================================
        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (suppressEvents || grid.SelectedRows.Count == 0) return;
            Event ev = grid.SelectedRows[0].Tag as Event;
            if (ev != null) ViewEvent(ev);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                if (keyword.Length == 0 && !chkDate.Checked && cmbFilter.SelectedIndex <= 0)
                {
                    MessageBox.Show("Enter a keyword, choose a category or tick a date to search.",
                        "Nothing to search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                RecordSearch(keyword);                         // increment searchFrequency
                if (chkDate.Checked && !datesWithEvents.Contains(dtpFilter.Value.Date))
                    MessageBox.Show("There are no events on " + dtpFilter.Value.ToString("dd MMM yyyy") + ".",
                        "No events on that date", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ApplyFilters();
                ShowRecommendations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressEvents) return;
            if (cmbFilter.SelectedIndex > 0)
                RecordSearch(cmbFilter.SelectedItem.ToString()); // selecting a category counts as a search
            ApplyFilters();
            ShowRecommendations();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            suppressEvents = true;
            txtSearch.Clear();
            cmbFilter.SelectedIndex = 0;
            chkDate.Checked = false;
            suppressEvents = false;
            ApplyFilters();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string title = txtTitle.Text.Trim();
                string category = cmbCategory.Text.Trim();
                string location = txtLocation.Text.Trim();

                if (title.Length == 0) { Warn("Please enter an event title.", txtTitle); return; }
                if (category.Length == 0) { Warn("Please enter or select a category.", cmbCategory); return; }
                if (location.Length == 0) { Warn("Please enter the event location.", txtLocation); return; }
                if (dtpDate.Value.Date < DateTime.Today)
                {
                    Warn("The event date cannot be in the past.", dtpDate);
                    return;
                }

                int categoriesBefore = categories.Count;
                AddEventToStructures(MakeEvent(title, dtpDate.Value, category, location, txtDescription.Text.Trim()));

                if (categories.Count != categoriesBefore)       // HashSet only grows for genuinely new categories
                    RefreshCategoryLists();

                txtTitle.Clear();
                txtLocation.Clear();
                txtDescription.Clear();
                cmbCategory.Text = string.Empty;
                dtpDate.Value = DateTime.Today;

                ApplyFilters();
                ShowRecommendations();
                MessageBox.Show("Event added successfully.", "Event added",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the event: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Warn(string message, Control focus)
        {
            MessageBox.Show(message, "Missing or invalid information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            try
            {
                if (recentlyViewed.Count == 0)
                {
                    MessageBox.Show("You have not viewed any events yet. Click an event in the list first.",
                        "Recently viewed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Event last = recentlyViewed.Pop();              // Stack pop (LIFO)
                MessageBox.Show(last.ToDetailText() + Environment.NewLine + Environment.NewLine +
                                "Remaining in history: " + recentlyViewed.Count,
                    "Most recently viewed event", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateCounters(CurrentShownCount());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read history: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNextQueue_Click(object sender, EventArgs e)
        {
            try
            {
                if (upcomingEvents.Count == 0)
                {
                    MessageBox.Show("All announcements in the queue have been processed.",
                        "Announcement queue", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Event next = upcomingEvents.Dequeue();          // Queue dequeue (FIFO)
                MessageBox.Show(next.ToDetailText() + Environment.NewLine + Environment.NewLine +
                                "Still in queue: " + upcomingEvents.Count,
                    "Next announcement", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateCounters(CurrentShownCount());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not process the queue: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LstRecommended_DoubleClick(object sender, EventArgs e)
        {
            RecommendationItem item = lstRecommended.SelectedItem as RecommendationItem;
            if (item != null) ViewEvent(item.Event);
        }
    }
}
