using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class StudentSchedulesForm : Form
    {
        private readonly int _studentId;

        public StudentSchedulesForm(int studentId)
        {
            InitializeComponent();
            _studentId = studentId;
            InitControls();
            LoadSchedules();
        }

        private void InitControls()
        {
            // Populate Day filter
            cboDayFilter.Items.Clear();
            cboDayFilter.Items.AddRange(new object[]
            {
                "All", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
            });
            cboDayFilter.SelectedIndex = 0;

            cboDayFilter.SelectedIndexChanged += (s, e) => LoadSchedules();
        }

        private void LoadSchedules()
        {
            try
            {
                string sql = @"
                    SELECT s.schedule_id AS ID,
                           u.name AS Staff,
                           s.course_name AS Course,
                           s.day AS Day,
                           TIME_FORMAT(s.time_start, '%H:%i') AS Start,
                           TIME_FORMAT(s.time_end, '%H:%i') AS End
                    FROM schedule s
                    LEFT JOIN users u ON s.staff_id = u.user_id
                    WHERE s.course_name IN (
                        SELECT course_name 
                        FROM enrollments 
                        WHERE student_id = @studentId
                    )
                ";

                // Filter by day if selected
                if (cboDayFilter.SelectedIndex > 0)
                {
                    sql += " AND s.day = @day ";
                }

                sql += @"
                    ORDER BY FIELD(s.day, 'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday','Sunday'), s.time_start
                ";

                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@studentId", _studentId),
                    new MySqlParameter("@day", cboDayFilter.SelectedItem?.ToString() ?? "")
                };

                if (cboDayFilter.SelectedIndex == 0)
                {
                    // If "All" selected, remove day parameter
                    parameters = new MySqlParameter[] { new MySqlParameter("@studentId", _studentId) };
                }

                DataTable dt = DbHelper.ExecuteQuery(sql, parameters);
                dgvSchedules.DataSource = dt;
                dgvSchedules.ClearSelection();
                lblStatus.Text = $"Loaded {dt.Rows.Count} schedule(s).";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load schedules: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
