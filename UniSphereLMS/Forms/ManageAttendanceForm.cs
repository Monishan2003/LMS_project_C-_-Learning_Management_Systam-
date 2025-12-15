using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Data;
using System.Windows.Forms;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class ManageAttendanceForm : Form
    {
        public ManageAttendanceForm()
        {
            InitializeComponent();
            LoadStudents();
        }

        // -------------------------------
        // LOAD STUDENTS FOR ATTENDANCE
        // -------------------------------
        private void LoadStudents()
        {
            try
            {
                string sql = @"
                    SELECT 
                        user_id AS ID,
                        name AS Student,
                        batch_id, -- keep for FK
                        (SELECT batch_name FROM batches WHERE batch_id = users.batch_id) AS Batch
                    FROM users 
                    WHERE role = 'Student' AND is_deleted = 0";

                DataTable dt = DbHelper.ExecuteQuery(sql);
                dgvAttendance.DataSource = dt;

                // Hide the batch_id column (we still need it for saving)
                if (dgvAttendance.Columns.Contains("batch_id"))
                    dgvAttendance.Columns["batch_id"].Visible = false;

                // Add checkbox column if not exists
                if (!dgvAttendance.Columns.Contains("Present"))
                {
                    DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                    chk.HeaderText = "Present?";
                    chk.Name = "Present";
                    dgvAttendance.Columns.Add(chk);
                }

                dgvAttendance.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Failed to load students:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------
        // SAVE ATTENDANCE
        // -------------------------------
        private void SaveAttendance()
        {
            DateTime selectedDate = dtpDate.Value.Date;

            try
            {
                foreach (DataGridViewRow row in dgvAttendance.Rows)
                {
                    if (row.IsNewRow) continue;

                    // Use DataRowView to access underlying DataTable
                    DataRowView drv = row.DataBoundItem as DataRowView;
                    if (drv == null) continue;

                    // Get student_id and batch_id safely
                    int studentId = drv["ID"] != DBNull.Value ? Convert.ToInt32(drv["ID"]) : 0;
                    int batchId = drv["batch_id"] != DBNull.Value ? Convert.ToInt32(drv["batch_id"]) : 0;

                    if (studentId == 0 || batchId == 0) continue; // skip invalid rows

                    // Get checkbox value
                    bool isPresent = row.Cells["Present"].Value != null &&
                                     Convert.ToBoolean(row.Cells["Present"].Value);

                    string status = isPresent ? "Present" : "Absent";

                    string sql = @"
                        INSERT INTO attendance
                        (student_id, batch_id, attendance_date, status)
                        VALUES
                        (@sid, @bid, @date, @status)";

                    DbHelper.ExecuteNonQuery(sql,
                        new MySqlParameter("@sid", studentId),
                        new MySqlParameter("@bid", batchId),
                        new MySqlParameter("@date", selectedDate),
                        new MySqlParameter("@status", status));
                }

                MessageBox.Show("✅ Attendance saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Optionally, show updated report for today
                LoadAttendanceReport(dtpDate.Value.Date, dtpDate.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Failed to save attendance:\n" + ex.Message,
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------
        // LOAD ATTENDANCE REPORT BY DATE RANGE
        // -------------------------------
        private void LoadAttendanceReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                string sql = @"
                    SELECT 
                        a.attendance_id AS 'ID',
                        u.name AS 'Student',
                        b.batch_name AS 'Batch',
                        a.attendance_date AS 'Date',
                        a.status AS 'Status'
                    FROM attendance a
                    JOIN users u ON a.student_id = u.user_id
                    JOIN batches b ON a.batch_id = b.batch_id
                    WHERE a.attendance_date BETWEEN @start AND @end
                    ORDER BY a.attendance_date ASC, u.name ASC";

                dgvAttendance.DataSource = DbHelper.ExecuteQuery(sql,
                    new MySqlParameter("@start", startDate.Date),
                    new MySqlParameter("@end", endDate.Date));

                dgvAttendance.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Failed to load report:\n" + ex.Message,
                    "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------
        // BUTTON EVENTS
        // -------------------------------
        private void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            SaveAttendance();
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            DateTime startDate = dtpDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;

            if (endDate < startDate)
            {
                MessageBox.Show("End Date cannot be before Start Date.", "Invalid Date Range",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadAttendanceReport(startDate, endDate);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void ManageAttendanceForm_Load(object sender, EventArgs e)
        {
            // Optionally, load today's attendance report on start
            LoadAttendanceReport(dtpDate.Value.Date, dtpDate.Value.Date);
        }

        private void dtpEndDate_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}