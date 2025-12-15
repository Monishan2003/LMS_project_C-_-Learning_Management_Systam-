using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using UniSphereLMS.Database;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace UniSphereLMS.Forms
{
    public partial class ForgotPasswordForm : Form
    {
        private string verificationCode;
        private string smtpEmail = "ut03304tic2024@gmail.com"; // 🔒 Replace with your Gmail
        private string smtpAppPassword = "ltda aaqa htcd jbij"; // 🔒 Use App Password

        public ForgotPasswordForm()
        {
            InitializeComponent();
        }

        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {
            pnlReset.Visible = false;
            pnlVerify.Visible = false;
        }

        // ============================
        // 📩 Send Verification Code
        // ============================
        private void BtnSendCode_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter your registered email.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Check email exists in database
                string sql = "SELECT COUNT(*) FROM users WHERE email = @em";
                object result = DbHelper.ExecuteScalar(sql, new MySqlParameter("@em", email));

                if (Convert.ToInt32(result) == 0)
                {
                    MessageBox.Show("Email not found. Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Generate random 6-digit code
                Random rnd = new Random();
                verificationCode = rnd.Next(100000, 999999).ToString();

                // Send email via Gmail SMTP
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(smtpEmail, "UniSphere LMS");
                    mail.To.Add(email);
                    mail.Subject = "UniSphere LMS - Password Reset Code";
                    mail.Body =
                        $"Dear user,\n\nYour password reset verification code is: {verificationCode}\n\n" +
                        $"Use this code within 10 minutes to reset your password.\n\n" +
                        $"Best regards,\nUniSphere LMS Team";
                    mail.IsBodyHtml = false;

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential(smtpEmail, smtpAppPassword);
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }

                MessageBox.Show("✅ Verification code sent to your email successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlVerify.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error sending email: " + ex.Message, "Mail Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================
        // 🔐 Verify Code
        // ============================
        private void BtnVerify_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() == verificationCode)
            {
                pnlReset.Visible = true;
                MessageBox.Show("✅ Code verified! You can now reset your password.", "Verified", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("❌ Incorrect verification code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================
        // 🔑 Reset Password
        // ============================
        private void BtnReset_Click(object sender, EventArgs e)
        {
            string newPass = txtNewPass.Text.Trim();
            string confirm = txtConfirmPass.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (newPass.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string sql = "UPDATE users SET password = @p WHERE email = @e";
                DbHelper.ExecuteNonQuery(sql,
                    new MySqlParameter("@p", newPass),
                    new MySqlParameter("@e", email));

                MessageBox.Show("✅ Password reset successfully! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error resetting password: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
