using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace UniSphereLMS.Forms
{
    public partial class UploadNotesForm : Form
    {
        private string connectionString;

        public UploadNotesForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MyConn"]?.ConnectionString
                               ?? "Server=localhost;Database=lms_db_new;Uid=root;Pwd=monishan=BIT1;";
            LoadCourses();
            LoadNotes();

            // Attach the event handler for cell clicks
            dgvNotes.CellContentClick += DgvNotes_CellContentClick;
        }

        // Load courses into ComboBox
        private void LoadCourses()
        {
            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand("SELECT id, course_name FROM courses", conn))
            {
                try
                {
                    conn.Open();
                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    cmbCourse.DataSource = dt;
                    cmbCourse.DisplayMember = "course_name";
                    cmbCourse.ValueMember = "id";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading courses: " + ex.Message);
                }
            }
        }

        // Load notes into DataGridView
        private void LoadNotes()
        {
            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand(
                "SELECT n.note_id, c.course_name, n.file_name FROM notes n JOIN courses c ON n.course_id = c.id", conn))
            {
                try
                {
                    conn.Open();
                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    dgvNotes.DataSource = dt;
                    dgvNotes.Columns["note_id"].Visible = false; // hide primary key
                    dgvNotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Add Delete button column if not already added
                    if (!dgvNotes.Columns.Contains("Delete"))
                    {
                        var btnColumn = new DataGridViewButtonColumn
                        {
                            HeaderText = "Action",
                            Name = "Delete",
                            Text = "Delete",
                            UseColumnTextForButtonValue = true
                        };
                        dgvNotes.Columns.Add(btnColumn);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading notes: " + ex.Message);
                }
            }
        }

        // Browse file
        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = openFileDialog1.FileName;
            }
        }

        // Upload new note
        private void BtnUpload_Click(object sender, EventArgs e)
        {
            if (cmbCourse.SelectedValue == null || string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("Please select a course and a file.");
                return;
            }

            int courseId = Convert.ToInt32(cmbCourse.SelectedValue);
            string filePath = txtFilePath.Text;
            string fileName = Path.GetFileName(filePath);
            byte[] fileData = File.ReadAllBytes(filePath);

            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand(
                "INSERT INTO notes (course_id, file_name, file_data) VALUES (@course, @name, @data)", conn))
            {
                cmd.Parameters.AddWithValue("@course", courseId);
                cmd.Parameters.AddWithValue("@name", fileName);
                cmd.Parameters.Add("@data", MySqlDbType.Blob).Value = fileData;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Notes uploaded successfully!");
                    LoadNotes(); // Refresh the grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Upload failed: " + ex.Message);
                }
            }
        }

        // Handle DataGridView cell clicks (Delete button or open file)
        private void DgvNotes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Delete button clicked
            if (dgvNotes.Columns[e.ColumnIndex].Name == "Delete")
            {
                int noteId = Convert.ToInt32(dgvNotes.Rows[e.RowIndex].Cells["note_id"].Value);
                var confirm = MessageBox.Show("Are you sure you want to delete this note?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using (var conn = new MySqlConnection(connectionString))
                    using (var cmd = new MySqlCommand("DELETE FROM notes WHERE note_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", noteId);
                        try
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            LoadNotes(); // Refresh grid
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Delete failed: " + ex.Message);
                        }
                    }
                }
            }
            // Click on file_name cell to open the file
            else if (e.ColumnIndex == dgvNotes.Columns["file_name"].Index)
            {
                int noteId = Convert.ToInt32(dgvNotes.Rows[e.RowIndex].Cells["note_id"].Value);
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand("SELECT file_name, file_data FROM notes WHERE note_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", noteId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string fileName = reader.GetString("file_name");
                            byte[] fileData = (byte[])reader["file_data"];
                            string tempPath = Path.Combine(Path.GetTempPath(), fileName);
                            File.WriteAllBytes(tempPath, fileData);
                            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
                        }
                    }
                }
            }
        }

        private void UploadNotesForm_Load(object sender, EventArgs e)
        {

        }
    }
}