using System;
using System.Data;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace UniSphereLMS.Forms
{
    public partial class RegistrationForm : Form
    {
        private string generatedOTP = "";
        private string connectionString = "Server=localhost;Database=lms_db_new;Uid=root;Pwd=monishan=BIT1;";

        // 🔐 Replace with your SMTP credentials
        private string smtpHost = "smtp.Gmail.com"; // e.g. smtp.office365.com, smtp.gmail.com
        private int smtpPort = 587;                      // 465 for SSL, 587 for TLS
        private bool smtpEnableSSL = true;
        private string smtpEmail = "ut03304tic2024@Gmail.com"; // sender address
        private string smtpPassword = "ltda aaqa htcd jbij"; // app password or SMTP key

        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void btnSendOTP_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                lblMsg.Text = "Please enter your email address.";
                return;
            }

            try
            {
                // Generate 6-digit OTP
                Random rnd = new Random();
                generatedOTP = rnd.Next(100000, 999999).ToString();

                // 🔧 Create SMTP client
                using (SmtpClient smtp = new SmtpClient(smtpHost, smtpPort))
                {
                    smtp.Credentials = new NetworkCredential(smtpEmail, smtpPassword);
                    smtp.EnableSsl = smtpEnableSSL;

                    MailMessage mail = new MailMessage
                    {
                        From = new MailAddress(smtpEmail, "UniSphere LMS"),
                        Subject = "Your UniSphere LMS OTP Code",
                        Body = $"Hello,\n\nYour One-Time Password (OTP) is: {generatedOTP}\n\nThis code expires in 5 minutes.\n\n- UniSphere LMS Team",
                        IsBodyHtml = false
                    };

                    mail.To.Add(email);
                    smtp.Send(mail);
                }

                lblMsg.ForeColor = Color.Green;
                lblMsg.Text = "✅ OTP sent successfully. Please check your email.";
                txtOTP.Enabled = true;
            }
            catch (Exception ex)
            {
                lblMsg.ForeColor = Color.Red;
                lblMsg.Text = $"Failed to send OTP: {ex.Message}";
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fname = txtFName.Text.Trim();
            string lname = txtLName.Text.Trim();
            string uname = txtUName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();
            string enteredOTP = txtOTP.Text.Trim();

            lblMsg.ForeColor = Color.Red;

            if (string.IsNullOrEmpty(fname) || string.IsNullOrEmpty(lname) ||
                string.IsNullOrEmpty(uname) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                lblMsg.Text = "All fields are required.";
                return;
            }

            if (password != confirmPassword)
            {
                lblMsg.Text = "Passwords do not match.";
                return;
            }

            if (enteredOTP != generatedOTP || string.IsNullOrEmpty(enteredOTP))
            {
                lblMsg.Text = "Invalid or missing OTP.";
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    // Check for duplicate user
                    MySqlCommand checkCmd = new MySqlCommand("SELECT COUNT(*) FROM users WHERE email=@Email OR username=@UName", con);
                    checkCmd.Parameters.AddWithValue("@Email", email);
                    checkCmd.Parameters.AddWithValue("@UName", uname);

                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (exists > 0)
                    {
                        lblMsg.Text = "User already exists with this email or username.";
                        return;
                    }

                    // Insert user data
                    MySqlCommand cmd = new MySqlCommand(
                        "INSERT INTO users (first_name, last_name, username, email, password) VALUES (@FName, @LName, @UName, @Email, @Password)",
                        con);

                    cmd.Parameters.AddWithValue("@FName", fname);
                    cmd.Parameters.AddWithValue("@LName", lname);
                    cmd.Parameters.AddWithValue("@UName", uname);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.ExecuteNonQuery();

                    lblMsg.ForeColor = Color.Green;
                    lblMsg.Text = "✅ Registration successful!";

                    // Clear inputs
                    txtFName.Clear();
                    txtLName.Clear();
                    txtUName.Clear();
                    txtEmail.Clear();
                    txtPassword.Clear();
                    txtConfirmPassword.Clear();
                    txtOTP.Clear();
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Database error: " + ex.Message;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {

        }
    }
}
