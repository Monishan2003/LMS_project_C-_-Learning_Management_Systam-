using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniSphereLMS.Forms
{
    partial class RegistrationForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label lblTitle;
        private Label lblMsg;
        private TextBox txtFName;
        private TextBox txtLName;
        private TextBox txtUName;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtOTP;
        private Button btnSendOTP;
        private Button btnRegister;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMsg = new System.Windows.Forms.Label();
            this.txtFName = new System.Windows.Forms.TextBox();
            this.txtLName = new System.Windows.Forms.TextBox();
            this.txtUName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.txtOTP = new System.Windows.Forms.TextBox();
            this.btnSendOTP = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.labFName = new System.Windows.Forms.Label();
            this.labLName = new System.Windows.Forms.Label();
            this.labUName = new System.Windows.Forms.Label();
            this.labEmail = new System.Windows.Forms.Label();
            this.labPassword = new System.Windows.Forms.Label();
            this.labConfirmPassword = new System.Windows.Forms.Label();
            this.labOTP = new System.Windows.Forms.Label();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(460, 80);
            this.headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(460, 80);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "User Registration";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMsg
            // 
            this.lblMsg.ForeColor = System.Drawing.Color.Red;
            this.lblMsg.Location = new System.Drawing.Point(80, 500);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(300, 30);
            this.lblMsg.TabIndex = 11;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtFName
            // 
            this.txtFName.Location = new System.Drawing.Point(80, 153);
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(300, 29);
            this.txtFName.TabIndex = 1;
            // 
            // txtLName
            // 
            this.txtLName.Location = new System.Drawing.Point(80, 212);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(300, 29);
            this.txtLName.TabIndex = 2;
            // 
            // txtUName
            // 
            this.txtUName.Location = new System.Drawing.Point(80, 269);
            this.txtUName.Name = "txtUName";
            this.txtUName.Size = new System.Drawing.Size(300, 29);
            this.txtUName.TabIndex = 3;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(80, 325);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(300, 29);
            this.txtEmail.TabIndex = 4;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(80, 431);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(300, 29);
            this.txtPassword.TabIndex = 6;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Location = new System.Drawing.Point(80, 489);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(300, 29);
            this.txtConfirmPassword.TabIndex = 7;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtOTP
            // 
            this.txtOTP.Location = new System.Drawing.Point(80, 556);
            this.txtOTP.Name = "txtOTP";
            this.txtOTP.Size = new System.Drawing.Size(300, 29);
            this.txtOTP.TabIndex = 8;
            // 
            // btnSendOTP
            // 
            this.btnSendOTP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnSendOTP.FlatAppearance.BorderSize = 0;
            this.btnSendOTP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendOTP.ForeColor = System.Drawing.Color.White;
            this.btnSendOTP.Location = new System.Drawing.Point(80, 370);
            this.btnSendOTP.Name = "btnSendOTP";
            this.btnSendOTP.Size = new System.Drawing.Size(300, 32);
            this.btnSendOTP.TabIndex = 5;
            this.btnSendOTP.Text = "Click Here to Send OTP";
            this.btnSendOTP.UseVisualStyleBackColor = false;
            this.btnSendOTP.Click += new System.EventHandler(this.btnSendOTP_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(80, 591);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(300, 35);
            this.btnRegister.TabIndex = 9;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(80, 632);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(300, 32);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // labFName
            // 
            this.labFName.AutoSize = true;
            this.labFName.Location = new System.Drawing.Point(80, 127);
            this.labFName.Name = "labFName";
            this.labFName.Size = new System.Drawing.Size(92, 23);
            this.labFName.TabIndex = 12;
            this.labFName.Text = "First Name";
            // 
            // labLName
            // 
            this.labLName.AutoSize = true;
            this.labLName.Location = new System.Drawing.Point(80, 186);
            this.labLName.Name = "labLName";
            this.labLName.Size = new System.Drawing.Size(91, 23);
            this.labLName.TabIndex = 13;
            this.labLName.Text = "Last Name";
            // 
            // labUName
            // 
            this.labUName.AutoSize = true;
            this.labUName.Location = new System.Drawing.Point(80, 244);
            this.labUName.Name = "labUName";
            this.labUName.Size = new System.Drawing.Size(95, 23);
            this.labUName.TabIndex = 14;
            this.labUName.Text = "User Name";
            // 
            // labEmail
            // 
            this.labEmail.AutoSize = true;
            this.labEmail.Location = new System.Drawing.Point(80, 301);
            this.labEmail.Name = "labEmail";
            this.labEmail.Size = new System.Drawing.Size(51, 23);
            this.labEmail.TabIndex = 15;
            this.labEmail.Text = "Email";
            // 
            // labPassword
            // 
            this.labPassword.AutoSize = true;
            this.labPassword.Location = new System.Drawing.Point(80, 405);
            this.labPassword.Name = "labPassword";
            this.labPassword.Size = new System.Drawing.Size(80, 23);
            this.labPassword.TabIndex = 16;
            this.labPassword.Text = "Password";
            // 
            // labConfirmPassword
            // 
            this.labConfirmPassword.AutoSize = true;
            this.labConfirmPassword.Location = new System.Drawing.Point(80, 463);
            this.labConfirmPassword.Name = "labConfirmPassword";
            this.labConfirmPassword.Size = new System.Drawing.Size(146, 23);
            this.labConfirmPassword.TabIndex = 17;
            this.labConfirmPassword.Text = "Confirm Password";
            // 
            // labOTP
            // 
            this.labOTP.AutoSize = true;
            this.labOTP.Location = new System.Drawing.Point(80, 530);
            this.labOTP.Name = "labOTP";
            this.labOTP.Size = new System.Drawing.Size(86, 23);
            this.labOTP.TabIndex = 18;
            this.labOTP.Text = "Enter OTP";
            // 
            // RegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(468, 805);
            this.Controls.Add(this.labOTP);
            this.Controls.Add(this.labConfirmPassword);
            this.Controls.Add(this.labPassword);
            this.Controls.Add(this.labEmail);
            this.Controls.Add(this.labUName);
            this.Controls.Add(this.labLName);
            this.Controls.Add(this.labFName);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.txtFName);
            this.Controls.Add(this.txtLName);
            this.Controls.Add(this.txtUName);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnSendOTP);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.txtOTP);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblMsg);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "RegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registration - UniSphere LMS";
            this.Load += new System.EventHandler(this.RegistrationForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Label labFName;
        private Label labLName;
        private Label labUName;
        private Label labEmail;
        private Label labPassword;
        private Label labConfirmPassword;
        private Label labOTP;
    }
}
