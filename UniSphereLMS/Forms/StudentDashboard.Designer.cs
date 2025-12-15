using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniSphereLMS.Forms
{
    partial class StudentDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        // UI controls (declared here only)
        private Panel sidePanel;
        private PictureBox pictureBoxLogo;
        private Button btnNotifications;
        private Button btnAssessments;
        private Button btnNotes;
        private Button btnSchedules;
        private FlowLayoutPanel coursesPanel;
        private Label lblTitle;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.sidePanel = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnNotifications = new System.Windows.Forms.Button();
            this.btnAssessments = new System.Windows.Forms.Button();
            this.btnNotes = new System.Windows.Forms.Button();
            this.btnSchedules = new System.Windows.Forms.Button();
            this.coursesPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.sidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // sidePanel
            // 
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(70)))), ((int)(((byte)(150)))));
            this.sidePanel.Controls.Add(this.btnLogout);
            this.sidePanel.Controls.Add(this.pictureBoxLogo);
            this.sidePanel.Controls.Add(this.btnNotifications);
            this.sidePanel.Controls.Add(this.btnAssessments);
            this.sidePanel.Controls.Add(this.btnNotes);
            this.sidePanel.Controls.Add(this.btnSchedules);
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(180, 700);
            this.sidePanel.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Red;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(12, 640);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(150, 40);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnNotifications
            // 
            this.btnNotifications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnNotifications.FlatAppearance.BorderSize = 0;
            this.btnNotifications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotifications.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNotifications.ForeColor = System.Drawing.Color.White;
            this.btnNotifications.Location = new System.Drawing.Point(12, 368);
            this.btnNotifications.Name = "btnNotifications";
            this.btnNotifications.Size = new System.Drawing.Size(150, 40);
            this.btnNotifications.TabIndex = 4;
            this.btnNotifications.Text = "Notifications";
            this.btnNotifications.UseVisualStyleBackColor = false;
            this.btnNotifications.Click += new System.EventHandler(this.BtnNotifications_Click);
            // 
            // btnAssessments
            // 
            this.btnAssessments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnAssessments.FlatAppearance.BorderSize = 0;
            this.btnAssessments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssessments.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAssessments.ForeColor = System.Drawing.Color.White;
            this.btnAssessments.Location = new System.Drawing.Point(15, 210);
            this.btnAssessments.Name = "btnAssessments";
            this.btnAssessments.Size = new System.Drawing.Size(150, 40);
            this.btnAssessments.TabIndex = 5;
            this.btnAssessments.Text = "Assessments";
            this.btnAssessments.UseVisualStyleBackColor = false;
            this.btnAssessments.Click += new System.EventHandler(this.BtnAssessments_Click);
            // 
            // btnNotes
            // 
            this.btnNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnNotes.FlatAppearance.BorderSize = 0;
            this.btnNotes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNotes.ForeColor = System.Drawing.Color.White;
            this.btnNotes.Location = new System.Drawing.Point(15, 133);
            this.btnNotes.Name = "btnNotes";
            this.btnNotes.Size = new System.Drawing.Size(150, 40);
            this.btnNotes.TabIndex = 6;
            this.btnNotes.Text = "Notes";
            this.btnNotes.UseVisualStyleBackColor = false;
            this.btnNotes.Click += new System.EventHandler(this.BtnNotes_Click);
            // 
            // btnSchedules
            // 
            this.btnSchedules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnSchedules.FlatAppearance.BorderSize = 0;
            this.btnSchedules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSchedules.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSchedules.ForeColor = System.Drawing.Color.White;
            this.btnSchedules.Location = new System.Drawing.Point(12, 287);
            this.btnSchedules.Name = "btnSchedules";
            this.btnSchedules.Size = new System.Drawing.Size(150, 40);
            this.btnSchedules.TabIndex = 7;
            this.btnSchedules.Text = "Schedules";
            this.btnSchedules.UseVisualStyleBackColor = false;
            this.btnSchedules.Click += new System.EventHandler(this.BtnSchedules_Click);
            // 
            // coursesPanel
            // 
            this.coursesPanel.AutoScroll = true;
            this.coursesPanel.BackColor = System.Drawing.Color.White;
            this.coursesPanel.Location = new System.Drawing.Point(200, 80);
            this.coursesPanel.Name = "coursesPanel";
            this.coursesPanel.Size = new System.Drawing.Size(900, 600);
            this.coursesPanel.TabIndex = 10;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblTitle.Location = new System.Drawing.Point(200, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(327, 46);
            this.lblTitle.TabIndex = 11;
            this.lblTitle.Text = "Student Dashboard";
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = global::UniSphereLMS.Properties.Resources.student;
            this.pictureBoxLogo.Location = new System.Drawing.Point(30, 20);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(120, 80);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 1;
            this.pictureBoxLogo.TabStop = false;
            // 
            // StudentDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.coursesPanel);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.sidePanel);
            this.Name = "StudentDashboardForm";
            this.Text = "Student Dashboard";
            this.Load += new System.EventHandler(this.StudentDashboardForm_Load);
            this.sidePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private Button btnLogout;
    }
}
