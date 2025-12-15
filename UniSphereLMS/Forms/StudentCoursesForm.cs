using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using UniSphereLMS.Database;

namespace UniSphereLMS.Forms
{
    public partial class StudentCoursesForm : Form
    {
        private int? _userId = null; // optional

        // Constructor for all students
        public StudentCoursesForm()
        {
            InitializeComponent();
            LoadCourses();
        }

        // Constructor for single student
        public StudentCoursesForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadCourses();
        }

        private void LoadCourses()
        {
            try
            {
                pnlCourses.Controls.Clear();

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd;

                    if (_userId.HasValue)
                    {
                        // Courses for a single student
                        string query = @"
                            SELECT c.course_name, c.course_code, c.credits, c.instructor
                            FROM courses c
                            JOIN student_coursessss sc ON sc.course_id = c.id
                            WHERE sc.student_id = @uid;
                        ";
                        cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@uid", _userId.Value);
                    }
                    else
                    {
                        // All courses with students
                        string query = @"
                            SELECT c.id AS course_id, c.course_name, c.course_code, c.credits, c.instructor,
                                   s.id AS student_id, s.name AS student_name
                            FROM courses c
                            LEFT JOIN student_coursessss sc ON sc.course_id = c.id
                            LEFT JOIN users s ON s.id = sc.student_id
                            ORDER BY c.course_name, s.name;
                        ";
                        cmd = new MySqlCommand(query, conn);
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (_userId.HasValue)
                        {
                            // Display for single student
                            while (reader.Read())
                            {
                                var coursePanel = new Panel
                                {
                                    Width = pnlCourses.ClientSize.Width - 25,
                                    Height = 120,
                                    BackColor = Color.FromArgb(236, 240, 241),
                                    Margin = new Padding(5)
                                };

                                var title = new Label
                                {
                                    Text = $"{reader["course_name"]} ({reader["course_code"]})",
                                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                                    Dock = DockStyle.Top,
                                    Padding = new Padding(10, 5, 0, 0)
                                };

                                var info = new Label
                                {
                                    Text = $"Instructor: {reader["instructor"]} | Credits: {reader["credits"]}",
                                    Font = new Font("Segoe UI", 10),
                                    Dock = DockStyle.Fill,
                                    Padding = new Padding(10, 5, 0, 0)
                                };

                                coursePanel.Controls.Add(info);
                                coursePanel.Controls.Add(title);
                                pnlCourses.Controls.Add(coursePanel);
                            }
                        }
                        else
                        {
                            // Display for all students
                            int lastCourseId = -1;
                            Panel coursePanel = null;
                            FlowLayoutPanel studentList = null;

                            while (reader.Read())
                            {
                                int courseId = Convert.ToInt32(reader["course_id"]);

                                if (courseId != lastCourseId)
                                {
                                    coursePanel = new Panel
                                    {
                                        Width = pnlCourses.ClientSize.Width - 25,
                                        Height = 120,
                                        BackColor = Color.FromArgb(236, 240, 241),
                                        Margin = new Padding(5)
                                    };

                                    var title = new Label
                                    {
                                        Text = $"{reader["course_name"]} ({reader["course_code"]})",
                                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                                        Dock = DockStyle.Top,
                                        Padding = new Padding(10, 5, 0, 0)
                                    };

                                    var info = new Label
                                    {
                                        Text = $"Instructor: {reader["instructor"]} | Credits: {reader["credits"]}",
                                        Font = new Font("Segoe UI", 10),
                                        Dock = DockStyle.Top,
                                        Padding = new Padding(10, 0, 0, 0)
                                    };

                                    studentList = new FlowLayoutPanel
                                    {
                                        Dock = DockStyle.Fill,
                                        AutoScroll = true,
                                        Padding = new Padding(10, 5, 0, 0)
                                    };

                                    coursePanel.Controls.Add(studentList);
                                    coursePanel.Controls.Add(info);
                                    coursePanel.Controls.Add(title);
                                    pnlCourses.Controls.Add(coursePanel);

                                    lastCourseId = courseId;
                                }

                                if (reader["student_id"] != DBNull.Value)
                                {
                                    Label studentLabel = new Label
                                    {
                                        Text = $"• {reader["student_name"]}",
                                        AutoSize = true,
                                        Font = new Font("Segoe UI", 9),
                                        Margin = new Padding(3, 2, 0, 0)
                                    };
                                    studentList.Controls.Add(studentLabel);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StudentCoursesForm_Load(object sender, EventArgs e)
        {

        }
    }
}
