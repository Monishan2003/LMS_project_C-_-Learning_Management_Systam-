using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class StudentDashboardForm : Form
    {
        private readonly int _userId;

        public StudentDashboardForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        public StudentDashboardForm() : this(0) { }

        private void StudentDashboardForm_Load(object sender, EventArgs e)
        {
            LoadStudentDetails();
            LoadDashboard();
        }

        // -------------------- Load student name --------------------
        private void LoadStudentDetails()
        {
            if (_userId <= 0) return;

            try
            {
                string sql = "SELECT name FROM users WHERE user_id = @uid LIMIT 1;";
                using (var conn = Database.DbConnection.GetConnection())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", _userId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string studentName = reader.GetString("name");
                            lblTitle.Text = $"Welcome, {studentName}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student info: " + ex.Message);
            }
        }

        // -------------------- Load any form into panel --------------------
        private void LoadFormInPanel(Form form)
        {
            coursesPanel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            coursesPanel.Controls.Add(form);
            form.Show();
        }

        // -------------------- Load default dashboard --------------------
        private void LoadDashboard()
        {
            coursesPanel.Controls.Clear();
            Label lbl = new Label()
            {
                Text = "Your recent activities and courses will appear here.",
                AutoSize = true,
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Black,
                Margin = new Padding(10)
            };
            coursesPanel.Controls.Add(lbl);
        }

        // -------------------- Navigation buttons --------------------
        

     

        private void BtnAssessments_Click(object sender, EventArgs e)
            => LoadFormInPanel(new StudentAssessmentForm());

        private void BtnNotes_Click(object sender, EventArgs e)
            => LoadFormInPanel(new NotesForm(_userId));

        private void BtnSchedules_Click(object sender, EventArgs e)
            => LoadFormInPanel(new StudentSchedulesForm(_userId));

        // -------------------- Notifications button --------------------
        private void BtnNotifications_Click(object sender, EventArgs e)
        {
            // Pass the current student ID to the notifications form
            LoadFormInPanel(new StudentsNotificationsForm(_userId));
        }

        // -------------------- Logout --------------------
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        
    }
}