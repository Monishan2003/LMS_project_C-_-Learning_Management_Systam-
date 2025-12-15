using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace UniSphereLMS.Forms
{
    public partial class UploadAssessmentForm : Form
    {
        private string connectionString;

        public UploadAssessmentForm()
        {
            InitializeComponent();

            connectionString = ConfigurationManager.ConnectionStrings["MyConn"]?.ConnectionString
                ?? "Server=localhost;Database=lms_db_new;Uid=root;Pwd=monishan=BIT1;";

            LoadSubjects();
            LoadAssessments();

            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        }

        // ============================================================
        // LOAD SUBJECTS
        // ============================================================
        private void LoadSubjects()
        {
            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand("SELECT subject_id, subject_name FROM subjects", conn))
            {
                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    cmbCourse.DataSource = dt;
                    cmbCourse.DisplayMember = "subject_name";
                    cmbCourse.ValueMember = "subject_id";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading subjects: " + ex.Message);
                }
            }
        }

        // ============================================================
        // LOAD ASSESSMENTS + BUTTONS
        // ============================================================
        private void LoadAssessments()
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                string sql = @"
                    SELECT a.assessment_id,
                           a.title,
                           a.deadline,
                           a.max_score,
                           s.subject_name,
                           a.file_name
                    FROM assessments a
                    JOIN subjects s ON a.subject_id = s.subject_id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    try
                    {
                        conn.Open();
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());

                        dataGridView1.DataSource = dt;

                        dataGridView1.Columns["assessment_id"].HeaderText = "ID";
                        dataGridView1.Columns["title"].HeaderText = "Title";
                        dataGridView1.Columns["deadline"].HeaderText = "Deadline";
                        dataGridView1.Columns["max_score"].HeaderText = "Max Score";
                        dataGridView1.Columns["subject_name"].HeaderText = "Subject";
                        dataGridView1.Columns["file_name"].HeaderText = "File";

                        AddButtonColumns();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading assessments: " + ex.Message);
                    }
                }
            }
        }

        // ============================================================
        // ADD VIEW + DELETE BUTTONS
        // ============================================================
        private void AddButtonColumns()
        {
            if (!dataGridView1.Columns.Contains("btnView"))
            {
                DataGridViewButtonColumn viewBtn = new DataGridViewButtonColumn();
                viewBtn.HeaderText = "View";
                viewBtn.Text = "View";
                viewBtn.UseColumnTextForButtonValue = true;
                viewBtn.Name = "btnView";
                dataGridView1.Columns.Insert(0, viewBtn);
            }

            if (!dataGridView1.Columns.Contains("btnDelete"))
            {
                DataGridViewButtonColumn deleteBtn = new DataGridViewButtonColumn();
                deleteBtn.HeaderText = "Delete";
                deleteBtn.Text = "Delete";
                deleteBtn.UseColumnTextForButtonValue = true;
                deleteBtn.Name = "btnDelete";
                dataGridView1.Columns.Insert(1, deleteBtn);
            }
        }

        // ============================================================
        // UPLOAD BLOB TO DB
        // ============================================================
        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (cmbCourse.SelectedValue == null || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Enter title and choose subject.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFilePath.Text) || !File.Exists(txtFilePath.Text))
            {
                MessageBox.Show("Choose a valid file to upload.");
                return;
            }

            try
            {
                byte[] fileBytes = File.ReadAllBytes(txtFilePath.Text);
                string fileName = Path.GetFileName(txtFilePath.Text);

                int subjectId = Convert.ToInt32(cmbCourse.SelectedValue);
                string title = txtTitle.Text.Trim();
                DateTime deadline = dtpDueDate.Value;

                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(
                    @"INSERT INTO assessments (title, subject_id, deadline, max_score, file_data, file_name)
                      VALUES (@title, @subject, @deadline, @max, @fileData, @fileName)", conn))
                {
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@subject", subjectId);
                    cmd.Parameters.AddWithValue("@deadline", deadline);
                    cmd.Parameters.AddWithValue("@max", 100);
                    cmd.Parameters.AddWithValue("@fileData", fileBytes);
                    cmd.Parameters.AddWithValue("@fileName", fileName);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Assessment uploaded successfully!");

                LoadAssessments();
                txtTitle.Clear();
                txtFilePath.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Upload failed: " + ex.Message);
            }
        }

        // ============================================================
        // VIEW / DELETE BUTTON HANDLER
        // ============================================================
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["assessment_id"].Value);

            if (colName == "btnView")
            {
                OpenAssessmentDocument(id);
            }

            if (colName == "btnDelete")
            {
                if (MessageBox.Show("Delete assessment?", "Confirm", MessageBoxButtons.YesNo)
                    == DialogResult.Yes)
                {
                    DeleteAssessment(id);
                    LoadAssessments();
                }
            }
        }

        // ============================================================
        // OPEN BLOB FILE
        // ============================================================
        private void OpenAssessmentDocument(int id)
        {
            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand(
                "SELECT file_data, file_name FROM assessments WHERE assessment_id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        MessageBox.Show("No document found.");
                        return;
                    }

                    byte[] fileData = reader["file_data"] as byte[];
                    string fileName = reader["file_name"].ToString();

                    if (fileData == null)
                    {
                        MessageBox.Show("No file uploaded for this assessment.");
                        return;
                    }

                    string tempPath = Path.Combine(Path.GetTempPath(), fileName);
                    File.WriteAllBytes(tempPath, fileData);

                    System.Diagnostics.Process.Start(tempPath);
                }
            }
        }

        // ============================================================
        // DELETE ASSESSMENT
        // ============================================================
        private void DeleteAssessment(int id)
        {
            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand(
                "DELETE FROM assessments WHERE assessment_id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Assessment deleted.");
        }

        // BROWSE FILE
        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                txtFilePath.Text = openFileDialog1.FileName;
        }
    }
}