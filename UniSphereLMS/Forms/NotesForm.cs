using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using UniSphereLMS.Database;
using System.IO;
using System.Diagnostics;

namespace UniSphereLMS.Forms
{
    public partial class NotesForm : Form
    {
        private readonly int _userId;

        public NotesForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void NotesForm_Load(object sender, EventArgs e)
        {
            LoadNotesGrid();
        }

        // Load notes into DataGridView
        private void LoadNotesGrid()
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    string query = @"
                        SELECT n.note_id, c.course_name, n.file_name
                        FROM notes n
                        JOIN courses c ON n.course_id = c.id;";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        conn.Open();
                        var dt = new System.Data.DataTable();
                        dt.Load(cmd.ExecuteReader());

                        dgvNotes.DataSource = dt;

                        dgvNotes.Columns["note_id"].Visible = false; // hide primary key
                        dgvNotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        // Add a clickable file column
                        if (!dgvNotes.Columns.Contains("Open"))
                        {
                            var btnColumn = new DataGridViewButtonColumn
                            {
                                HeaderText = "Open File",
                                Name = "Open",
                                Text = "Open",
                                UseColumnTextForButtonValue = true
                            };
                            dgvNotes.Columns.Add(btnColumn);
                        }

                        dgvNotes.CellContentClick -= DgvNotes_CellContentClick;
                        dgvNotes.CellContentClick += DgvNotes_CellContentClick;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading notes: " + ex.Message);
            }
        }

        // Open file when clicking Open button
        private void DgvNotes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvNotes.Columns[e.ColumnIndex].Name == "Open")
            {
                int noteId = Convert.ToInt32(dgvNotes.Rows[e.RowIndex].Cells["note_id"].Value);
                using (var conn = DbConnection.GetConnection())
                using (var cmd = new MySqlCommand("SELECT file_name, file_data FROM notes WHERE note_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", noteId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string fileName = reader["file_name"].ToString();
                            byte[] fileData = (byte[])reader["file_data"];
                            string tempPath = Path.Combine(Path.GetTempPath(), fileName);
                            File.WriteAllBytes(tempPath, fileData);
                            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
                        }
                    }
                }
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            new StudentDashboardForm(_userId).Show();
            this.Close();
        }
    }
}