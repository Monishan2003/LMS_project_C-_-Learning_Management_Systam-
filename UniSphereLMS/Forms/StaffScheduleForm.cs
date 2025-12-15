using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class StaffScheduleForm : Form
    {
        public StaffScheduleForm()
        {
            InitializeComponent();
            InitControls();
            LoadStaff();
            LoadCourses();
            LoadSchedules();
            dgvSchedules.ClearSelection();
        }

        private void InitControls()
        {
            // Days of week
            cboDay.Items.Clear();
            cboDay.Items.AddRange(new object[]
            {
                "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
            });
            cboDay.SelectedIndex = 0;

            // TimePickers show only time
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.CustomFormat = "HH:mm";
            dtpStart.ShowUpDown = true;

            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.CustomFormat = "HH:mm";
            dtpEnd.ShowUpDown = true;
        }

        private void LoadStaff()
        {
            try
            {
                // load staff and lecturers
                var dt = DbHelper.ExecuteQuery(
                    "SELECT user_id, name FROM users WHERE role IN ('Staff','Lecturer')"
                );
                cboStaff.DataSource = dt;
                cboStaff.DisplayMember = "name";
                cboStaff.ValueMember = "user_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load staff: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCourses()
        {
            try
            {
                // Load distinct course names (no is_deleted filter)
                var dt = DbHelper.ExecuteQuery("SELECT DISTINCT course_name FROM courses");

                cboCourse.Items.Clear();
                foreach (DataRow r in dt.Rows)
                    cboCourse.Items.Add(r["course_name"].ToString());

                if (cboCourse.Items.Count > 0)
                    cboCourse.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load courses: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                    ORDER BY FIELD(s.day, 'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday','Sunday'), s.time_start;
                ";
                dgvSchedules.DataSource = DbHelper.ExecuteQuery(sql);
                dgvSchedules.ClearSelection();
                lblStatus.Text = $"Loaded {dgvSchedules.Rows.Count} schedule(s).";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load schedules: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput(out int staffId, out string courseName, out string day, out string startTime, out string endTime)
        {
            staffId = 0; courseName = ""; day = ""; startTime = ""; endTime = "";

            if (cboStaff.SelectedValue == null)
            {
                MessageBox.Show("Please select a staff member.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            staffId = Convert.ToInt32(cboStaff.SelectedValue);
            courseName = cboCourse.Text.Trim();
            day = cboDay.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(courseName))
            {
                MessageBox.Show("Please enter/select a course name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Format times as HH:mm:ss (MySQL TIME compatible)
            startTime = dtpStart.Value.ToString("HH:mm:ss");
            endTime = dtpEnd.Value.ToString("HH:mm:ss");

            TimeSpan tsStart = TimeSpan.Parse(dtpStart.Value.ToString("HH:mm"));
            TimeSpan tsEnd = TimeSpan.Parse(dtpEnd.Value.ToString("HH:mm"));

            if (tsEnd <= tsStart)
            {
                MessageBox.Show("End time must be after start time.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int staffId, out string courseName, out string day, out string startTime, out string endTime))
                return;

            try
            {
                string sql = @"INSERT INTO schedule (staff_id, course_name, day, time_start, time_end)
                               VALUES (@sid, @cname, @day, @tstart, @tend)";
                DbHelper.ExecuteNonQuery(sql,
                    new MySqlParameter("@sid", staffId),
                    new MySqlParameter("@cname", courseName),
                    new MySqlParameter("@day", day),
                    new MySqlParameter("@tstart", startTime),
                    new MySqlParameter("@tend", endTime)
                );
                LoadSchedules();
                MessageBox.Show("Schedule added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add schedule: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSchedules.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a schedule to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvSchedules.SelectedRows[0].Cells["ID"].Value);

            if (MessageBox.Show("Delete selected schedule?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM schedule WHERE schedule_id=@id", new MySqlParameter("@id", id));
                LoadSchedules();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete schedule: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSchedules_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSchedules.SelectedRows.Count == 0) return;

            var row = dgvSchedules.SelectedRows[0];

            string staffName = row.Cells["Staff"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(staffName))
            {
                for (int i = 0; i < cboStaff.Items.Count; i++)
                {
                    var drv = (DataRowView)cboStaff.Items[i];
                    if (drv["name"].ToString() == staffName)
                    {
                        cboStaff.SelectedIndex = i;
                        break;
                    }
                }
            }

            cboCourse.Text = row.Cells["Course"].Value?.ToString() ?? "";
            cboDay.SelectedItem = row.Cells["Day"].Value?.ToString() ?? cboDay.Items[0];

            if (TimeSpan.TryParse(row.Cells["Start"].Value?.ToString(), out TimeSpan tsStart))
                dtpStart.Value = DateTime.Today.Add(tsStart);

            if (TimeSpan.TryParse(row.Cells["End"].Value?.ToString(), out TimeSpan tsEnd))
                dtpEnd.Value = DateTime.Today.Add(tsEnd);
        }

        private void StaffScheduleForm_Load(object sender, EventArgs e)
        {
            // Nothing needed here for now
        }
    }
}
