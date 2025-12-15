using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniSphereLMS.Forms
{
    partial class ForgotPasswordForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnSendCode;
        private Panel pnlVerify;
        private TextBox txtCode;
        private Button btnVerify;
        private Label lblCode;
        private Panel pnlReset;
        private Label lblNewPass;
        private Label lblConfirmPass;
        private TextBox txtNewPass;
        private TextBox txtConfirmPass;
        private Button btnReset;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();
            this.btnSendCode = new Button();
            this.pnlVerify = new Panel();
            this.lblCode = new Label();
            this.txtCode = new TextBox();
            this.btnVerify = new Button();
            this.pnlReset = new Panel();
            this.lblNewPass = new Label();
            this.lblConfirmPass = new Label();
            this.txtNewPass = new TextBox();
            this.txtConfirmPass = new TextBox();
            this.btnReset = new Button();
            this.btnCancel = new Button();
            this.pnlVerify.SuspendLayout();
            this.pnlReset.SuspendLayout();
            this.SuspendLayout();
            // 
            // Form Style
            // 
            this.BackColor = Color.FromArgb(235, 245, 255);
            this.ClientSize = new Size(480, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Forgot Password";
            this.Load += new EventHandler(this.ForgotPasswordForm_Load);

            // 
            // lblTitle
            // 
            this.lblTitle.Text = "🔐 Forgot Password";
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(40, 60, 120);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(110, 30);

            // 
            // lblEmail
            // 
            this.lblEmail.Text = "Enter your registered Email:";
            this.lblEmail.Font = new Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblEmail.Location = new Point(60, 100);
            this.lblEmail.AutoSize = true;

            // 
            // txtEmail
            // 
            this.txtEmail.Location = new Point(60, 130);
            this.txtEmail.Size = new Size(340, 30);
            this.txtEmail.Font = new Font("Segoe UI", 10F);

            // 
            // btnSendCode
            // 
            this.btnSendCode.Text = "Send Code";
            this.btnSendCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSendCode.BackColor = Color.FromArgb(70, 130, 255);
            this.btnSendCode.ForeColor = Color.White;
            this.btnSendCode.FlatStyle = FlatStyle.Flat;
            this.btnSendCode.Location = new Point(150, 180);
            this.btnSendCode.Size = new Size(180, 40);
            this.btnSendCode.Click += new EventHandler(this.BtnSendCode_Click);

            // 
            // pnlVerify
            // 
            this.pnlVerify.Location = new Point(40, 240);
            this.pnlVerify.Size = new Size(400, 100);
            this.pnlVerify.Visible = false;

            // 
            // lblCode
            // 
            this.lblCode.Text = "Enter Verification Code:";
            this.lblCode.Font = new Font("Segoe UI", 10F);
            this.lblCode.Location = new Point(10, 10);
            this.lblCode.AutoSize = true;

            // 
            // txtCode
            // 
            this.txtCode.Location = new Point(10, 40);
            this.txtCode.Size = new Size(200, 30);

            // 
            // btnVerify
            // 
            this.btnVerify.Text = "Verify";
            this.btnVerify.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnVerify.BackColor = Color.FromArgb(0, 180, 130);
            this.btnVerify.ForeColor = Color.White;
            this.btnVerify.FlatStyle = FlatStyle.Flat;
            this.btnVerify.Location = new Point(230, 38);
            this.btnVerify.Size = new Size(120, 35);
            this.btnVerify.Click += new EventHandler(this.BtnVerify_Click);

            this.pnlVerify.Controls.Add(lblCode);
            this.pnlVerify.Controls.Add(txtCode);
            this.pnlVerify.Controls.Add(btnVerify);

            // 
            // pnlReset
            // 
            this.pnlReset.Location = new Point(40, 360);
            this.pnlReset.Size = new Size(400, 130);
            this.pnlReset.Visible = false;

            // 
            // lblNewPass
            // 
            this.lblNewPass.Text = "New Password:";
            this.lblNewPass.Font = new Font("Segoe UI", 10F);
            this.lblNewPass.Location = new Point(10, 10);

            // 
            // txtNewPass
            // 
            this.txtNewPass.Location = new Point(150, 10);
            this.txtNewPass.Size = new Size(220, 30);
            this.txtNewPass.PasswordChar = '•';

            // 
            // lblConfirmPass
            // 
            this.lblConfirmPass.Text = "Confirm Password:";
            this.lblConfirmPass.Font = new Font("Segoe UI", 10F);
            this.lblConfirmPass.Location = new Point(10, 50);

            // 
            // txtConfirmPass
            // 
            this.txtConfirmPass.Location = new Point(150, 50);
            this.txtConfirmPass.Size = new Size(220, 30);
            this.txtConfirmPass.PasswordChar = '•';

            // 
            // btnReset
            // 
            this.btnReset.Text = "Reset Password";
            this.btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnReset.BackColor = Color.FromArgb(60, 130, 230);
            this.btnReset.ForeColor = Color.White;
            this.btnReset.FlatStyle = FlatStyle.Flat;
            this.btnReset.Location = new Point(10, 90);
            this.btnReset.Size = new Size(170, 35);
            this.btnReset.Click += new EventHandler(this.BtnReset_Click);

            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancel.BackColor = Color.FromArgb(255, 80, 80);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Location = new Point(200, 90);
            this.btnCancel.Size = new Size(170, 35);
            this.btnCancel.Click += new EventHandler(this.BtnCancel_Click);

            this.pnlReset.Controls.Add(lblNewPass);
            this.pnlReset.Controls.Add(txtNewPass);
            this.pnlReset.Controls.Add(lblConfirmPass);
            this.pnlReset.Controls.Add(txtConfirmPass);
            this.pnlReset.Controls.Add(btnReset);
            this.pnlReset.Controls.Add(btnCancel);

            // 
            // Add Controls
            // 
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(btnSendCode);
            this.Controls.Add(pnlVerify);
            this.Controls.Add(pnlReset);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
