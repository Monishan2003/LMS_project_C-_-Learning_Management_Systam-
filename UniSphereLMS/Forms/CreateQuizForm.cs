using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace UniSphereLMS.Forms
{
    public partial class CreateQuizForm : Form
    {
        private string connectionString =
            "Server=localhost;Database=lms_db_new;Uid=root;Pwd=monishan=BIT1;";

        public CreateQuizForm()
        {
            InitializeComponent();
            LoadSubjects();   // FIXED — now loading subjects instead of courses
            LoadQuizzes();
        }

        // -------------------------------------------------------
        // Load Subjects (FIXED)
        // -------------------------------------------------------
        private void LoadSubjects()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(
                "SELECT subject_id, subject_name FROM subjects", conn))
            {
                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    cmbCourse.DataSource = dt;
                    cmbCourse.DisplayMember = "subject_name";
                    cmbCourse.ValueMember = "subject_id";  // THIS FIXES THE FOREIGN KEY ERROR
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading subjects: " + ex.Message);
                }
            }
        }

        // -------------------------------------------------------
        // Load quizzes from quizzes table
        // -------------------------------------------------------
        private void LoadQuizzes()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(
                "SELECT quiz_id, title, subject_id, created_at FROM quizzes", conn))
            {
                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    dgvQuizzes.DataSource = dt;

                    dgvQuizzes.Columns["quiz_id"].HeaderText = "Quiz ID";
                    dgvQuizzes.Columns["title"].HeaderText = "Quiz Title";
                    dgvQuizzes.Columns["subject_id"].HeaderText = "Subject ID";
                    dgvQuizzes.Columns["created_at"].HeaderText = "Created On";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading quizzes: " + ex.Message);
                }
            }
        }

        // -------------------------------------------------------
        // Add new quiz (FIXED subject_id)
        // -------------------------------------------------------
        private void btnAddQuiz_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQuizName.Text) || cmbCourse.SelectedValue == null)
            {
                MessageBox.Show("Please enter quiz name and select a subject.");
                return;
            }

            string quizName = txtQuizName.Text.Trim();
            int subjectId = Convert.ToInt32(cmbCourse.SelectedValue);  // FIXED

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO quizzes (title, subject_id) VALUES (@title, @subject)", conn))
            {
                cmd.Parameters.AddWithValue("@title", quizName);
                cmd.Parameters.AddWithValue("@subject", subjectId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Quiz created successfully!");
                    txtQuizName.Clear();
                    LoadQuizzes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to create quiz: " + ex.Message);
                }
            }
        }

        // -------------------------------------------------------
        // Add Question
        // -------------------------------------------------------
        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            if (dgvQuizzes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a quiz first.");
                return;
            }

            int quizId = Convert.ToInt32(dgvQuizzes.SelectedRows[0].Cells["quiz_id"].Value);

            string qText = txtQuestion.Text.Trim();
            string a = txtOptionA.Text.Trim();
            string b = txtOptionB.Text.Trim();
            string c = txtOptionC.Text.Trim();
            string d = txtOptionD.Text.Trim();
            string correct = cmbCorrectAnswer.Text;

            if (string.IsNullOrWhiteSpace(qText) ||
                string.IsNullOrWhiteSpace(a) ||
                string.IsNullOrWhiteSpace(b) ||
                string.IsNullOrWhiteSpace(c) ||
                string.IsNullOrWhiteSpace(d) ||
                string.IsNullOrWhiteSpace(correct))
            {
                MessageBox.Show("Please fill all question fields.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(
                @"INSERT INTO questions
                (quiz_id, question_text, option_a, option_b, option_c, option_d, correct_answer, marks)
                VALUES (@quiz, @text, @a, @b, @c, @d, @correct, 1)", conn))
            {
                cmd.Parameters.AddWithValue("@quiz", quizId);
                cmd.Parameters.AddWithValue("@text", qText);
                cmd.Parameters.AddWithValue("@a", a);
                cmd.Parameters.AddWithValue("@b", b);
                cmd.Parameters.AddWithValue("@c", c);
                cmd.Parameters.AddWithValue("@d", d);
                cmd.Parameters.AddWithValue("@correct", correct);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Question added successfully!");

                    txtQuestion.Clear();
                    txtOptionA.Clear();
                    txtOptionB.Clear();
                    txtOptionC.Clear();
                    txtOptionD.Clear();
                    cmbCorrectAnswer.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding question: " + ex.Message);
                }
            }
        }
    }
}