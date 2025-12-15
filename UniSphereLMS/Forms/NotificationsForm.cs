using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class NotificationsForm : Form
    {
        private int _userId;

        public NotificationsForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void NotificationsForm_Load(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            try
            {
                pnlNotifications.Controls.Clear();

                using (var conn = DbConnection.GetConnection())
                {
                    string query = "SELECT title, message, date FROM notifications WHERE user_id = @uid ORDER BY date DESC;";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _userId);
                        conn.Open();

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var notificationPanel = new Panel()
                                {
                                    Width = 400,
                                    Height = 120,
                                    BackColor = Color.FromArgb(236, 240, 241),
                                    Margin = new Padding(10),
                                    Padding = new Padding(10)
                                };

                                var title = new Label()
                                {
                                    Text = reader["title"].ToString(),
                                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                                    ForeColor = Color.FromArgb(52, 73, 94),
                                    Dock = DockStyle.Top,
                                    Height = 25
                                };

                                var message = new Label()
                                {
                                    Text = reader["message"].ToString(),
                                    Font = new Font("Segoe UI", 10),
                                    ForeColor = Color.FromArgb(44, 62, 80),
                                    Dock = DockStyle.Fill
                                };

                                var dateLabel = new Label()
                                {
                                    Text = Convert.ToDateTime(reader["date"]).ToString("MMM dd, yyyy hh:mm tt"),
                                    Font = new Font("Segoe UI", 8, FontStyle.Italic),
                                    ForeColor = Color.Gray,
                                    Dock = DockStyle.Bottom
                                };

                                notificationPanel.Controls.Add(message);
                                notificationPanel.Controls.Add(dateLabel);
                                notificationPanel.Controls.Add(title);

                                pnlNotifications.Controls.Add(notificationPanel);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading notifications: " + ex.Message);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            new StudentDashboardForm(_userId).Show();
            this.Close();
        }
    }
}
