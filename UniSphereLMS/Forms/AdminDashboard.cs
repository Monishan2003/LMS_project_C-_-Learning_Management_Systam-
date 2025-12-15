using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniSphereLMS.Forms
{
    public partial class AdminDashboard : Form
    {
        private int _userId;

        // Constructor that requires userId
        public AdminDashboard(int userId)
        {
            InitializeComponent();
            _userId = userId;

            // Load default module
            LoadModule(new ManageUsersForm());
            lblHeaderTitle.Text = "Manage Users";
        }

        // Optional: Parameterless constructor if you want to test without userId
        public AdminDashboard() : this(0) { }

        // Load submodule forms into panelMain
        private void LoadModule(Form module)
        {
            panelMain.Controls.Clear();
            module.TopLevel = false;
            module.FormBorderStyle = FormBorderStyle.None;
            module.Dock = DockStyle.Fill;
            panelMain.Controls.Add(module);
            module.Show();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            LoadModule(new ManageUsersForm());
            lblHeaderTitle.Text = "Manage Users";
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            LoadModule(new ManageCoursesForm());
            lblHeaderTitle.Text = "Manage Courses";
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            LoadModule(new ManageAttendanceForm());
            lblHeaderTitle.Text = "Manage Attendance";
        }

        private void btnGrades_Click(object sender, EventArgs e)
        {
            LoadModule(new GradesForm());
            lblHeaderTitle.Text = "Grades";
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            LoadModule(new ManageNotificationsForm());
            lblHeaderTitle.Text = "Notifications";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
            // Optional custom painting
        }

        private void BtnUploadNotes_Click(object sender, EventArgs e)
        {
            LoadModule(new UploadNotesForm());
            lblHeaderTitle.Text = "Upload Notes";
        }
    }
}
