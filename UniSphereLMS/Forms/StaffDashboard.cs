using System;
using System.Drawing;
using System.Windows.Forms;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class StaffDashboard : Form
    {
        private int _userId;

        // Constructor that accepts userId
        public StaffDashboard(int userId)
        {
            InitializeComponent();
            _userId = userId;

            lblHeaderTitle.Text = "Welcome, Staff Member 👋";
            LoadDefaultView();

            // Attach event handlers
            btnAttendance.Click += BtnAttendance_Click;
            btnGrades.Click += BtnGrades_Click;
            btnNotifications.Click += BtnNotifications_Click;
            btnSchedule.Click += BtnSchedule_Click;
            btnLogout.Click += BtnLogout_Click;
        }

        // Optional parameterless constructor for testing
        public StaffDashboard() : this(0) { }

        private void LoadDefaultView()
        {
            lblHeaderTitle.Text = "Dashboard Overview";
            panelMain.Controls.Clear();

            Label lblWelcome = new Label
            {
                Text = "Welcome to the Staff Dashboard.\nUse the sidebar to manage attendance, grades, notifications, and schedule.",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.FromArgb(50, 50, 50),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            panelMain.Controls.Add(lblWelcome);
        }

        private void LoadForm(Form form)
        {
            panelMain.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelMain.Controls.Add(form);
            form.Show();
        }

        private void BtnAttendance_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Manage Attendance";
            LoadForm(new ManageAttendanceForm());
        }

        private void BtnGrades_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Manage Grades";
            LoadForm(new GradesForm());
        }

        private void BtnNotifications_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Notifications";
            LoadForm(new ManageNotificationsForm());
        }

        private void BtnSchedule_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Add Schedule";
            LoadForm(new StaffScheduleForm());
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtnUploadNotes_Click(object sender, EventArgs e)
        {
            LoadForm(new UploadNotesForm());
            lblHeaderTitle.Text = "Upload Notes";
        }

        private void btnUploadNotes_Click(object sender, EventArgs e)
        {

        }
    }
}
