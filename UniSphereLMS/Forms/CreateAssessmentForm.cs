using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class CreateAssessmentForm : Form
    {
        public CreateAssessmentForm()
        {
            InitializeComponent();
            LoadCourses();
            LoadAssessments();
        }

        // ============================
        // ✅ Load Courses into ComboBox
        // ============================
        private void LoadCourses()
        {
            try
            {
                string sql = "SELECT course_id, course_name FROM courses ORDER BY course_name ASC";
                DataTable dt = DbHelper.ExecuteQuery(sql);

                cmbCourse.DataSource = dt;
                cmbCourse.DisplayMember = "course_name";
                cmbCourse.ValueMember = "course_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message);
            }
        }

        // ============================
        // ✅ Load Assessments into Grid
        // ============================
        private void LoadAssessments()
        {
            try
            {
                string sql = @"SELECT a.assessment_id, c.course_name AS 'Course',
                                      a.title AS 'Title', a.description AS 'Description',
                                      a.total_marks AS 'Marks', a.due_date AS 'Due Date'
                               FROM assessments a
                               JOIN courses c ON a.course_id = c.course_id
                               ORDER BY a.assessment_id DESC";

                dgvAssessments.DataSource = DbHelper.ExecuteQuery(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assessments: " + ex.Message);
            }
        }

        // ============================
        // ✅ ADD New Assessment
        // ============================
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbCourse.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            try
            {
                string sql = @"INSERT INTO assessments (course_id, title, description, total_marks, due_date)
                               VALUES (@course, @title, @desc, @marks, @due)";
                DbHelper.ExecuteNonQuery(sql,
                    new MySqlParameter("@course", cmbCourse.SelectedValue),
                    new MySqlParameter("@title", txtTitle.Text.Trim()),
                    new MySqlParameter("@desc", txtDesc.Text.Trim()),
                    new MySqlParameter("@marks", numMarks.Value),
                    new MySqlParameter("@due", dtpDue.Value));

                MessageBox.Show("Assessment added successfully!");
                LoadAssessments();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding assessment: " + ex.Message);
            }
        }

        // ============================
        // ✅ EDIT Selected Assessment
        // ============================
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvAssessments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an assessment first.");
                return;
            }

            int id = Convert.ToInt32(dgvAssessments.SelectedRows[0].Cells["assessment_id"].Value);

            try
            {
                string sql = @"UPDATE assessments 
                               SET course_id=@course, title=@title, description=@desc, total_marks=@marks, due_date=@due
                               WHERE assessment_id=@id";
                DbHelper.ExecuteNonQuery(sql,
                    new MySqlParameter("@course", cmbCourse.SelectedValue),
                    new MySqlParameter("@title", txtTitle.Text.Trim()),
                    new MySqlParameter("@desc", txtDesc.Text.Trim()),
                    new MySqlParameter("@marks", numMarks.Value),
                    new MySqlParameter("@due", dtpDue.Value),
                    new MySqlParameter("@id", id));

                MessageBox.Show("Assessment updated successfully!");
                LoadAssessments();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating assessment: " + ex.Message);
            }
        }

        // ============================
        // ✅ DELETE Selected Assessment
        // ============================
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAssessments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an assessment first.");
                return;
            }

            int id = Convert.ToInt32(dgvAssessments.SelectedRows[0].Cells["assessment_id"].Value);
            string title = dgvAssessments.SelectedRows[0].Cells["Title"].Value.ToString();

            if (MessageBox.Show($"Delete '{title}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM assessments WHERE assessment_id=@id";
                    DbHelper.ExecuteNonQuery(sql, new MySqlParameter("@id", id));

                    MessageBox.Show("Assessment deleted successfully!");
                    LoadAssessments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting assessment: " + ex.Message);
                }
            }
        }

        // ============================
        // ✅ REFRESH Grid
        // ============================
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadAssessments();
        }

        // ============================
        // ✅ Clear input fields
        // ============================
        private void ClearInputs()
        {
            txtTitle.Clear();
            txtDesc.Clear();
            numMarks.Value = 100;
            if (cmbCourse.Items.Count > 0) cmbCourse.SelectedIndex = 0;
            dtpDue.Value = DateTime.Now;
        }
    }
}
