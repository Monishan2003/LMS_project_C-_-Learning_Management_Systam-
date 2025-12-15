using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class ManageNotificationsForm : Form
    {
        public ManageNotificationsForm()
        {
            InitializeComponent();
            LoadUsersDropdown();
            LoadNotifications();
        }

        // -------------------- LOAD NOTIFICATIONS --------------------
        private void LoadNotifications()
        {
            try
            {
                dgvNotifs.DataSource = DbHelper.ExecuteQuery(
                    "SELECT notification_id AS 'ID', user_id AS 'User', title AS 'Title', message AS 'Message', created_at AS 'Date & Time' FROM notifications ORDER BY created_at DESC");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading notifications: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------- LOAD STUDENTS IN DROPDOWN --------------------
        private void LoadUsersDropdown()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteQuery(
                    "SELECT user_id, name FROM users WHERE role='student' ORDER BY name");

                cmbUsers.Items.Clear();
                cmbUsers.Items.Add("All Students"); // Index 0

                foreach (DataRow row in dt.Rows)
                {
                    cmbUsers.Items.Add(new ComboboxItem
                    {
                        Text = row["name"].ToString(),
                        Value = row["user_id"].ToString()
                    });
                }

                cmbUsers.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load students: " + ex.Message);
            }
        }

        // -------------------- SEND NOTIFICATION --------------------
        private void btnSend_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Please enter both Title and Message.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (cmbUsers.SelectedIndex == 0)
                {
                    // SEND TO ALL STUDENTS
                    DbHelper.ExecuteNonQuery(
                        "INSERT INTO notifications (user_id, title, message, created_at) " +
                        "SELECT user_id, @t, @m, NOW() FROM users WHERE role='student'",
                        new MySqlParameter("@t", title),
                        new MySqlParameter("@m", message));

                    MessageBox.Show("Notification sent to ALL students.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // SEND TO SELECTED STUDENT
                    ComboboxItem item = (ComboboxItem)cmbUsers.SelectedItem;

                    DbHelper.ExecuteNonQuery(
                        "INSERT INTO notifications (user_id, title, message, created_at) VALUES (@uid, @t, @m, NOW())",
                        new MySqlParameter("@uid", item.Value),
                        new MySqlParameter("@t", title),
                        new MySqlParameter("@m", message));

                    MessageBox.Show($"Notification sent to {item.Text}.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtTitle.Clear();
                txtMessage.Clear();
                LoadNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending notification: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------- DELETE NOTIFICATION --------------------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvNotifs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a notification to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int notifId = Convert.ToInt32(dgvNotifs.SelectedRows[0].Cells["ID"].Value);

            if (MessageBox.Show("Are you sure you want to delete this notification?",
                "Confirm Delete", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    DbHelper.ExecuteNonQuery(
                        "DELETE FROM notifications WHERE notification_id=@id",
                        new MySqlParameter("@id", notifId));

                    LoadNotifications();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting notification: " + ex.Message,
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadNotifications();
            LoadUsersDropdown();
        }

        private void ManageNotificationsForm_Load(object sender, EventArgs e)
        {

        }
    }

    // -------------------- DROPDOWN ITEM CLASS --------------------
    public class ComboboxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public override string ToString() => Text;
    }
}
