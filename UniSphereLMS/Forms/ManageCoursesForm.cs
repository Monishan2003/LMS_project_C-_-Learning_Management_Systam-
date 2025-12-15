using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using UniSphereLMS.Database;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace UniSphereLMS
{
    public partial class ManageCoursesForm : Form
    {
        private int selectedCourseId = -1;

        public ManageCoursesForm()
        {
            InitializeComponent();
            LoadCourses();
        }

        // ------------------- Load Courses -------------------
        private void LoadCourses()
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id AS 'ID', course_name AS 'Course Name', course_code AS 'Code', credits AS 'Credits', instructor AS 'Instructor' FROM courses";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCourses.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------- Add Course -------------------
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO courses (course_name, course_code, credits, instructor) VALUES (@name, @code, @credits, @instructor)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@code", txtCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@credits", txtCredits.Text.Trim());
                    cmd.Parameters.AddWithValue("@instructor", txtInstructor.Text.Trim());
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("✅ Course added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadCourses();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding course: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------- Edit Course -------------------
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedCourseId <= 0)
            {
                MessageBox.Show("⚠️ Please select a course to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE courses SET course_name=@name, course_code=@code, credits=@credits, instructor=@instructor WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@code", txtCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@credits", txtCredits.Text.Trim());
                    cmd.Parameters.AddWithValue("@instructor", txtInstructor.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedCourseId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("✅ Course updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadCourses();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating course: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------- Delete Course -------------------
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCourseId <= 0)
            {
                MessageBox.Show("⚠️ Please select a course to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this course?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM courses WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", selectedCourseId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("🗑️ Course deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadCourses();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting course: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------- Refresh -------------------
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadCourses();
            ClearInputs();
        }

        // ------------------- Select Course from Grid -------------------
        private void DgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCourses.Rows[e.RowIndex];
                selectedCourseId = Convert.ToInt32(row.Cells["ID"].Value);
                txtName.Text = row.Cells["Course Name"].Value.ToString();
                txtCode.Text = row.Cells["Code"].Value.ToString();
                txtCredits.Text = row.Cells["Credits"].Value.ToString();
                txtInstructor.Text = row.Cells["Instructor"].Value.ToString();
            }
        }

        // ------------------- Helpers -------------------
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtCredits.Text) ||
                string.IsNullOrWhiteSpace(txtInstructor.Text))
            {
                MessageBox.Show("⚠️ Please fill all fields before proceeding.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtCredits.Text, out _))
            {
                MessageBox.Show("⚠️ Credits must be a number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtCode.Clear();
            txtCredits.Clear();
            txtInstructor.Clear();
            selectedCourseId = -1;
        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ManageCoursesForm_Load(object sender, EventArgs e)
        {

        }
    }
}
