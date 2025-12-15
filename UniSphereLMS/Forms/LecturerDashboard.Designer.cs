using System.Drawing;
using System.Windows.Forms;

namespace UniSphereLMS.Forms
{
    partial class LecturerDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelSidebar;
        private Panel panelMain;
        private PictureBox pictureBoxLogo;
        private Button btnUploadNotes;
        private Button btnUploadAssessment;
        private Button btnCreateQuiz;
        private Button btnLogout;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.btnUploadNotes = new System.Windows.Forms.Button();
            this.btnUploadAssessment = new System.Windows.Forms.Button();
            this.btnCreateQuiz = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(70)))), ((int)(((byte)(150)))));
            this.panelSidebar.Controls.Add(this.pictureBoxLogo);
            this.panelSidebar.Controls.Add(this.btnUploadNotes);
            this.panelSidebar.Controls.Add(this.btnUploadAssessment);
            this.panelSidebar.Controls.Add(this.btnCreateQuiz);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(200, 700);
            this.panelSidebar.TabIndex = 1;
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = global::UniSphereLMS.Properties.Resources.download1;
            this.pictureBoxLogo.Location = new System.Drawing.Point(45, 10);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(110, 110);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            // 
            // btnUploadNotes
            // 
            this.btnUploadNotes.BackColor = System.Drawing.Color.Teal;
            this.btnUploadNotes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadNotes.ForeColor = System.Drawing.Color.White;
            this.btnUploadNotes.Location = new System.Drawing.Point(25, 150);
            this.btnUploadNotes.Name = "btnUploadNotes";
            this.btnUploadNotes.Size = new System.Drawing.Size(150, 40);
            this.btnUploadNotes.TabIndex = 1;
            this.btnUploadNotes.Text = "Upload Notes";
            this.btnUploadNotes.UseVisualStyleBackColor = false;
            this.btnUploadNotes.Click += new System.EventHandler(this.BtnUploadNotes_Click);
            // 
            // btnUploadAssessment
            // 
            this.btnUploadAssessment.BackColor = System.Drawing.Color.Teal;
            this.btnUploadAssessment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadAssessment.ForeColor = System.Drawing.Color.White;
            this.btnUploadAssessment.Location = new System.Drawing.Point(25, 210);
            this.btnUploadAssessment.Name = "btnUploadAssessment";
            this.btnUploadAssessment.Size = new System.Drawing.Size(150, 40);
            this.btnUploadAssessment.TabIndex = 2;
            this.btnUploadAssessment.Text = "Upload Assessment";
            this.btnUploadAssessment.UseVisualStyleBackColor = false;
            this.btnUploadAssessment.Click += new System.EventHandler(this.BtnUploadAssessment_Click);
            // 
            // btnCreateQuiz
            // 
            this.btnCreateQuiz.BackColor = System.Drawing.Color.Teal;
            this.btnCreateQuiz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateQuiz.ForeColor = System.Drawing.Color.White;
            this.btnCreateQuiz.Location = new System.Drawing.Point(25, 270);
            this.btnCreateQuiz.Name = "btnCreateQuiz";
            this.btnCreateQuiz.Size = new System.Drawing.Size(150, 40);
            this.btnCreateQuiz.TabIndex = 3;
            this.btnCreateQuiz.Text = "Create Quiz";
            this.btnCreateQuiz.UseVisualStyleBackColor = false;
            this.btnCreateQuiz.Click += new System.EventHandler(this.BtnCreateQuiz_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.DarkRed;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(25, 610);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(150, 40);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(200, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(900, 700);
            this.panelMain.TabIndex = 0;
            this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMain_Paint);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(10, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Lecturer Dashboard";
            // 
            // LecturerDashboard
            // 
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.Name = "LecturerDashboard";
            this.Text = "Lecturer Dashboard";
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
