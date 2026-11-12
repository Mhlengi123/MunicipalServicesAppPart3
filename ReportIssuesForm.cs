using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public class ReportIssuesForm : Form
    {
        private TextBox txtLocation;
        private ComboBox cmbCategory;
        private RichTextBox rtbDescription;
        private Label lblAttachment;
        private Label lblEngage;
        private ProgressBar progress;
        private string attachmentPath = string.Empty;

        public ReportIssuesForm()
        {
            Theme.StyleForm(this, "Report Issues");
            ClientSize = new Size(620, 560);
            MinimumSize = new Size(560, 540);

            Label title = new Label();
            title.Text = "Report an Issue";
            title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            title.ForeColor = Theme.Primary;
            title.SetBounds(20, 10, 580, 38);
            Controls.Add(title);

            Controls.Add(Theme.MakeLabel("Location:", 20, 60, 100, 24));
            txtLocation = new TextBox();
            txtLocation.SetBounds(130, 58, 470, 27);
            txtLocation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtLocation.TextChanged += FieldChanged;
            Controls.Add(txtLocation);

            Controls.Add(Theme.MakeLabel("Category:", 20, 98, 100, 24));
            cmbCategory = new ComboBox();
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] { "Sanitation", "Roads", "Utilities" });
            cmbCategory.SetBounds(130, 96, 220, 27);
            cmbCategory.SelectedIndexChanged += FieldChanged;
            Controls.Add(cmbCategory);

            Controls.Add(Theme.MakeLabel("Description:", 20, 138, 100, 24));
            rtbDescription = new RichTextBox();
            rtbDescription.SetBounds(130, 136, 470, 170);
            rtbDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbDescription.TextChanged += FieldChanged;
            Controls.Add(rtbDescription);

            Button btnAttach = Theme.MakeButton("Attach Image/Document", 130, 320, 200, 32, BtnAttach_Click);
            Controls.Add(btnAttach);
            lblAttachment = Theme.MakeLabel("No file attached", 340, 320, 260, 32);
            lblAttachment.AutoEllipsis = true;
            lblAttachment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblAttachment);

            // Engagement feature: progress bar + encouraging message
            Controls.Add(Theme.MakeLabel("Report progress:", 20, 380, 120, 24));
            progress = new ProgressBar();
            progress.SetBounds(130, 382, 470, 22);
            progress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progress.Minimum = 0;
            progress.Maximum = 100;
            Controls.Add(progress);

            lblEngage = new Label();
            lblEngage.SetBounds(130, 410, 470, 44);
            lblEngage.ForeColor = Theme.Primary;
            lblEngage.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblEngage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblEngage);

            Button btnSubmit = Theme.MakeButton("Submit", 130, 480, 180, 40, BtnSubmit_Click);
            Button btnBack = Theme.MakeButton("Back to Main Menu", 330, 480, 180, 40, delegate { Close(); });
            btnSubmit.Anchor = btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(btnSubmit);
            Controls.Add(btnBack);

            UpdateProgress();
        }

        private void FieldChanged(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void UpdateProgress()
        {
            int steps = 0;
            if (txtLocation.Text.Trim().Length > 0) steps++;
            if (cmbCategory.SelectedIndex >= 0) steps++;
            if (rtbDescription.Text.Trim().Length > 0) steps++;
            if (attachmentPath.Length > 0) steps++;

            progress.Value = steps * 25;
            string[] messages =
            {
                "Let's get started - tell us where the problem is!",
                "Great start! Now choose a category.",
                "Nice work! Describe what you have seen.",
                "Almost there - a photo helps the team respond faster (optional).",
                "Excellent! Your report is complete - thank you for helping your community!"
            };
            lblEngage.Text = messages[steps];
        }

        private void BtnAttach_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Title = "Attach an image or document";
                    dlg.Filter = "Images and documents|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.pdf;*.doc;*.docx;*.txt|All files|*.*";
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        attachmentPath = dlg.FileName; // just store the path
                        lblAttachment.Text = Path.GetFileName(attachmentPath);
                        UpdateProgress();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not attach the file: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtLocation.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Please enter the location of the issue.", "Missing information",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtLocation.Focus();
                    return;
                }
                if (cmbCategory.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a category.", "Missing information",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCategory.Focus();
                    return;
                }
                if (rtbDescription.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Please describe the issue.", "Missing information",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    rtbDescription.Focus();
                    return;
                }

                Issue issue = new Issue();
                issue.Id = AppData.Issues.Count + 1;
                issue.Location = txtLocation.Text.Trim();
                issue.Category = cmbCategory.SelectedItem.ToString();
                issue.Description = rtbDescription.Text.Trim();
                issue.AttachmentPath = attachmentPath;
                issue.ReportedOn = DateTime.Now;
                AppData.Issues.Add(issue);

                // Part 3: every reported issue becomes a trackable service request
                ServiceRequest request = RequestManager.Instance.Submit(
                    issue.Location, issue.Category, issue.Description, issue.AttachmentPath);

                MessageBox.Show("Thank you! Your issue has been reported.\nYour tracking ID is: " + request.Id +
                                "\nUse it under Service Request Status to follow the progress.",
                    "Report submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtLocation.Clear();
                cmbCategory.SelectedIndex = -1;
                rtbDescription.Clear();
                attachmentPath = string.Empty;
                lblAttachment.Text = "No file attached";
                UpdateProgress();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit the report: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
