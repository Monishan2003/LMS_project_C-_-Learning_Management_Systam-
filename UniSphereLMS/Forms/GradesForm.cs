using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace UniSphereLMS.Forms
{
    public partial class GradesForm : Form
    {
        private string connectionString = "Server=localhost;Database=lms_db_new;Uid=root;Pwd=monishan=BIT1;";

        public GradesForm()
        {
            InitializeComponent();
            LoadGrades();
        }

        private void LoadGrades()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM grades", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvGrades.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading grades: " + ex.Message);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtStudentId.Text == "" || txtCourseId.Text == "" || txtGradeValue.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO grades (student_id, course_id, grade_value) VALUES (@sid, @cid, @val)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@sid", txtStudentId.Text);
                    cmd.Parameters.AddWithValue("@cid", txtCourseId.Text);
                    cmd.Parameters.AddWithValue("@val", txtGradeValue.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Grade added successfully!");
                    LoadGrades();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding grade: " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvGrades.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a grade to update.");
                return;
            }

            int gradeId = Convert.ToInt32(dgvGrades.SelectedRows[0].Cells["grade_id"].Value);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE grades SET student_id=@sid, course_id=@cid, grade_value=@val WHERE grade_id=@gid";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@sid", txtStudentId.Text);
                    cmd.Parameters.AddWithValue("@cid", txtCourseId.Text);
                    cmd.Parameters.AddWithValue("@val", txtGradeValue.Text);
                    cmd.Parameters.AddWithValue("@gid", gradeId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Grade updated successfully!");
                    LoadGrades();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating grade: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvGrades.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a grade to delete.");
                return;
            }

            int gradeId = Convert.ToInt32(dgvGrades.SelectedRows[0].Cells["grade_id"].Value);

            if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM grades WHERE grade_id=@gid";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@gid", gradeId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Grade deleted successfully!");
                        LoadGrades();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting grade: " + ex.Message);
                    }
                }
            }
        }

        private void dgvGrades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtStudentId.Text = dgvGrades.Rows[e.RowIndex].Cells["student_id"].Value.ToString();
                txtCourseId.Text = dgvGrades.Rows[e.RowIndex].Cells["course_id"].Value.ToString();
                txtGradeValue.Text = dgvGrades.Rows[e.RowIndex].Cells["grade_value"].Value.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtStudentId.Clear();
            txtCourseId.Clear();
            txtGradeValue.Clear();
        }

        private void GradesForm_Load(object sender, EventArgs e)
        {

        }
    }
}
