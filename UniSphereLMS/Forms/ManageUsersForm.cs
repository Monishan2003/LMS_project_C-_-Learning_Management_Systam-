using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class ManageUsersForm : Form
    {
        public ManageUsersForm()
        {
            InitializeComponent();
            LoadUsers();
            dgvUsers.ClearSelection();
        }

        private void LoadUsers()
        {
            try
            {
                string sql = @"SELECT user_id, name AS 'Name', email AS 'Email', role AS 'Role',
                                      is_admin_verified AS 'Approved'
                               FROM users WHERE is_deleted = 0";
                dgvUsers.DataSource = DbHelper.ExecuteQuery(sql);
                dgvUsers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Failed to load users:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString() ?? "Student";

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please fill in both Name and Email.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = @"INSERT INTO users (name, email, password_hash, role, is_verified, is_admin_verified, is_deleted)
                               VALUES (@n, @e, @p, @r, 1, 1, 0)";
                DbHelper.ExecuteNonQuery(sql,
                    new MySqlParameter("@n", name),
                    new MySqlParameter("@e", email),
                    new MySqlParameter("@p", "default123"),
                    new MySqlParameter("@r", role));
                LoadUsers();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a user to edit.");
                return;
            }

            int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["user_id"].Value);
            string newName = txtName.Text.Trim();
            string newEmail = txtEmail.Text.Trim();
            string newRole = cmbRole.SelectedItem?.ToString() ?? "Student";

            if (string.IsNullOrEmpty(newName) || string.IsNullOrEmpty(newEmail))
            {
                MessageBox.Show("Name and Email cannot be empty.");
                return;
            }

            try
            {
                string sql = @"UPDATE users 
                               SET name=@n, email=@e, role=@r 
                               WHERE user_id=@id";
                DbHelper.ExecuteNonQuery(sql,
                    new MySqlParameter("@n", newName),
                    new MySqlParameter("@e", newEmail),
                    new MySqlParameter("@r", newRole),
                    new MySqlParameter("@id", id));
                LoadUsers();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Edit failed:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a user to delete.");
                return;
            }

            int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["user_id"].Value);
            DialogResult confirm = MessageBox.Show("Are you sure to delete this user?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    DbHelper.ExecuteNonQuery("UPDATE users SET is_deleted = 1 WHERE user_id=@id",
                        new MySqlParameter("@id", id));
                    LoadUsers();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete failed:\n" + ex.Message);
                }
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.SelectedRows.Count > 0)
            {
                txtName.Text = dgvUsers.SelectedRows[0].Cells["Name"].Value.ToString();
                txtEmail.Text = dgvUsers.SelectedRows[0].Cells["Email"].Value.ToString();
                cmbRole.SelectedItem = dgvUsers.SelectedRows[0].Cells["Role"].Value.ToString();
            }
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtEmail.Clear();
            cmbRole.SelectedIndex = 3; // Student default
        }

        private void ManageUsersForm_Load(object sender, EventArgs e)
        {

        }
    }
}
