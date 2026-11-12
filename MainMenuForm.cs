using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            Theme.StyleForm(this, "Municipal Services Application");
            ClientSize = new Size(480, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label title = new Label();
            title.Text = "Municipal Services";
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Theme.Primary;
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.SetBounds(0, 25, 480, 50);
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = "Serving the citizens of South Africa";
            sub.TextAlign = ContentAlignment.MiddleCenter;
            sub.SetBounds(0, 75, 480, 25);
            Controls.Add(sub);

            Button btnReport = Theme.MakeButton("Report Issues", 90, 130, 300, 55, BtnReport_Click);
            Button btnEvents = Theme.MakeButton("Local Events and Announcements", 90, 205, 300, 55, BtnEvents_Click);
            Button btnStatus = Theme.MakeButton("Service Request Status", 90, 280, 300, 55, BtnStatus_Click);
            Controls.Add(btnReport);
            Controls.Add(btnEvents);
            Controls.Add(btnStatus);
        }

        private void BtnReport_Click(object sender, EventArgs e)
        {
            OpenChild(new ReportIssuesForm());
        }

        private void BtnEvents_Click(object sender, EventArgs e)
        {
            OpenChild(new EventsForm());
        }

        private void BtnStatus_Click(object sender, EventArgs e)
        {
            OpenChild(new ServiceRequestStatusForm());
        }

        private void OpenChild(Form child)
        {
            try
            {
                Hide();
                child.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open the page: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                child.Dispose();
                Show();
            }
        }
    }
}
