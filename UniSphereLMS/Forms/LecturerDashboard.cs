using System;
using System.Windows.Forms;

namespace UniSphereLMS.Forms
{
    public partial class LecturerDashboard : Form
    {
        private int _userId;

        public LecturerDashboard(int userId)
        {
            InitializeComponent();
            _userId = userId;

            // Load default module when form opens
            LoadModule(new UploadNotesForm());
            lblTitle.Text = "Upload Notes";

            // Attach button events
            btnUploadNotes.Click += BtnUploadNotes_Click;
            btnUploadAssessment.Click += BtnUploadAssessment_Click;
            btnCreateQuiz.Click += BtnCreateQuiz_Click;
            btnLogout.Click += BtnLogout_Click;
        }

        public LecturerDashboard() : this(0) { }

        /// <summary>
        /// Loads a child form into panelMain
        /// </summary>
        private void LoadModule(Form module)
        {
            panelMain.Controls.Clear();
            module.TopLevel = false;
            module.FormBorderStyle = FormBorderStyle.None;
            module.Dock = DockStyle.Fill;
            panelMain.Controls.Add(module);
            module.Show();
        }

        private void BtnUploadNotes_Click(object sender, EventArgs e)
        {
            LoadModule(new UploadNotesForm());
            lblTitle.Text = "Upload Notes";
        }

        private void BtnUploadAssessment_Click(object sender, EventArgs e)
        {
            LoadModule(new UploadAssessmentForm());
            lblTitle.Text = "Upload Assessment";
        }

        private void BtnCreateQuiz_Click(object sender, EventArgs e)
        {
            LoadModule(new CreateQuizForm());
            lblTitle.Text = "Create Quiz";
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
