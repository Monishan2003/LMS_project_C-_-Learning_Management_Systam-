using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BCrypt.Net;

namespace UniSphereLMS.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new string[] { "Admin", "Staff", "Lecturer", "Student" });
            cmbRole.SelectedIndex = 3; // Default = Student
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var reg = new RegistrationForm();
            reg.ShowDialog();
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var fp = new ForgotPasswordForm();
            fp.ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                lblStatus.Text = "Please fill all fields.";
                return;
            }

            // Hardcoded Admin Login
            if (email.Equals("admin@.com", StringComparison.OrdinalIgnoreCase) &&
                password == "admin123" &&
                role == "Admin")
            {
                MessageBox.Show("Welcome Admin!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AppSession.CurrentUserId = 1;
                AppSession.CurrentUserName = "System Administrator";
                AppSession.CurrentUserRole = "Admin";

                OpenDashboardForRole("Admin", 1);
                return;
            }

            // Database login for other users
            try
            {
                string sql = @"SELECT user_id, name, email, password_hash, role, is_admin_verified, 
                                      failed_login_attempts, is_deleted
                               FROM users
                               WHERE email = @email AND role = @role AND is_deleted = 0
                               LIMIT 1;";

                using (var conn = Database.DbConnection.GetConnection())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@role", role);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            lblStatus.Text = "Invalid credentials or role.";
                            return;
                        }

                        reader.Read();
                        int userId = reader.GetInt32("user_id");
                        string storedHash = reader["password_hash"] != DBNull.Value ? reader.GetString("password_hash") : "";
                        bool isAdminVerified = reader.GetBoolean("is_admin_verified");
                        int failedAttempts = reader["failed_login_attempts"] != DBNull.Value ? reader.GetInt32("failed_login_attempts") : 0;
                        bool isDeleted = reader.GetBoolean("is_deleted");

                        if (isDeleted)
                        {
                            lblStatus.Text = "Account not available.";
                            return;
                        }

                        const int MAX_FAILED = 5;
                        if (failedAttempts >= MAX_FAILED)
                        {
                            lblStatus.Text = "Account locked due to multiple failed logins. Contact admin.";
                            return;
                        }

                        bool passwordOk;
                        try
                        {
                            passwordOk = BCrypt.Net.BCrypt.Verify(password, storedHash);
                        }
                        catch
                        {
                            passwordOk = (password == storedHash); // Legacy fallback
                        }

                        if (!passwordOk)
                        {
                            IncrementFailedLogin(userId, failedAttempts + 1);
                            lblStatus.Text = $"Invalid credentials ({failedAttempts + 1}/{MAX_FAILED}).";
                            return;
                        }

                        ResetFailedLogin(userId);

                        if (role == "Student" && !isAdminVerified)
                        {
                            lblStatus.Text = "Account pending admin approval.";
                            return;
                        }

                        // ✅ Login success
                        AppSession.CurrentUserId = userId;
                        AppSession.CurrentUserName = reader["name"].ToString();
                        AppSession.CurrentUserRole = role;

                        OpenDashboardForRole(role, userId);
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Login error: " + ex.Message;
            }
        }

        private void OpenDashboardForRole(string role, int userId)
        {
            this.Hide();
            Form dash = null;

            switch (role)
            {
                case "Admin":
                    dash = new AdminDashboard(userId);
                    break;
                case "Staff":
                    dash = new StaffDashboard(userId);
                    break;
                case "Lecturer":
                    dash = new LecturerDashboard(userId);
                    break;
                case "Student":
                    // ✅ Pass the userId to fix the error
                    dash = new StudentDashboardForm(userId);
                    break;
                default:
                    MessageBox.Show("Unknown role.");
                    this.Show();
                    return;
            }

            dash.FormClosed += (s, e) => { this.Show(); };
            dash.Show();
        }


        private void IncrementFailedLogin(int userId, int newCount)
        {
            string sql = "UPDATE users SET failed_login_attempts = @cnt, updated_at = NOW() WHERE user_id = @uid";
            Database.DbHelper.ExecuteNonQuery(sql,
                new MySqlParameter("@cnt", newCount),
                new MySqlParameter("@uid", userId));
        }

        private void ResetFailedLogin(int userId)
        {
            string sql = "UPDATE users SET failed_login_attempts = 0, last_login_at = NOW(), updated_at = NOW() WHERE user_id = @uid";
            Database.DbHelper.ExecuteNonQuery(sql, new MySqlParameter("@uid", userId));
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {
        }
    }

    // Session container
    public static class AppSession
    {
        public static int CurrentUserId { get; set; }
        public static string CurrentUserName { get; set; }
        public static string CurrentUserRole { get; set; }
    }
}
