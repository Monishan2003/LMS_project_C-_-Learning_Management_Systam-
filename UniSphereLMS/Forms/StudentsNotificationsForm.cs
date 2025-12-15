using System.Windows.Forms;

namespace UniSphereLMS.Forms
{
    public partial class StudentsNotificationsForm : Form
    {
        private readonly int _studentId;

        // Constructor with student ID
        public StudentsNotificationsForm(int studentId)
        {
            InitializeComponent();
            _studentId = studentId;
            // No content, just opens inside the dashboard panel
        }
    }
}