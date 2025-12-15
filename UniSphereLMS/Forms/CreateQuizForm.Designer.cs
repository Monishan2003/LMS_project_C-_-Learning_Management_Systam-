using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniSphereLMS.Forms
{
    partial class CreateQuizForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblQuizName;
        private TextBox txtQuizName;
        private ComboBox cmbCourse;
        private Label lblCourse;
        private Button btnAddQuiz;

        private Label lblQuestion;
        private TextBox txtQuestion;
        private Label lblOptionA;
        private TextBox txtOptionA;
        private Label lblOptionB;
        private TextBox txtOptionB;
        private Label lblOptionC;
        private TextBox txtOptionC;
        private Label lblOptionD;
        private TextBox txtOptionD;
        private Label lblCorrectAnswer;
        private ComboBox cmbCorrectAnswer;
        private Button btnAddQuestion;

        private DataGridView dgvQuizzes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblQuizName = new System.Windows.Forms.Label();
            this.txtQuizName = new System.Windows.Forms.TextBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.cmbCourse = new System.Windows.Forms.ComboBox();
            this.btnAddQuiz = new System.Windows.Forms.Button();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.lblOptionA = new System.Windows.Forms.Label();
            this.txtOptionA = new System.Windows.Forms.TextBox();
            this.lblOptionB = new System.Windows.Forms.Label();
            this.txtOptionB = new System.Windows.Forms.TextBox();
            this.lblOptionC = new System.Windows.Forms.Label();
            this.txtOptionC = new System.Windows.Forms.TextBox();
            this.lblOptionD = new System.Windows.Forms.Label();
            this.txtOptionD = new System.Windows.Forms.TextBox();
            this.lblCorrectAnswer = new System.Windows.Forms.Label();
            this.cmbCorrectAnswer = new System.Windows.Forms.ComboBox();
            this.btnAddQuestion = new System.Windows.Forms.Button();
            this.dgvQuizzes = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuizzes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblQuizName
            // 
            this.lblQuizName.AutoSize = true;
            this.lblQuizName.Location = new System.Drawing.Point(20, 20);
            this.lblQuizName.Name = "lblQuizName";
            this.lblQuizName.Size = new System.Drawing.Size(76, 16);
            this.lblQuizName.TabIndex = 0;
            this.lblQuizName.Text = "Quiz Name:";
            // 
            // txtQuizName
            // 
            this.txtQuizName.Location = new System.Drawing.Point(120, 18);
            this.txtQuizName.Name = "txtQuizName";
            this.txtQuizName.Size = new System.Drawing.Size(200, 22);
            this.txtQuizName.TabIndex = 1;
            // 
            // lblCourse
            // 
            this.lblCourse.AutoSize = true;
            this.lblCourse.Location = new System.Drawing.Point(350, 20);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(53, 16);
            this.lblCourse.TabIndex = 2;
            this.lblCourse.Text = "Course:";
            // 
            // cmbCourse
            // 
            this.cmbCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCourse.Location = new System.Drawing.Point(410, 18);
            this.cmbCourse.Name = "cmbCourse";
            this.cmbCourse.Size = new System.Drawing.Size(200, 24);
            this.cmbCourse.TabIndex = 3;
            // 
            // btnAddQuiz
            // 
            this.btnAddQuiz.Location = new System.Drawing.Point(630, 15);
            this.btnAddQuiz.Name = "btnAddQuiz";
            this.btnAddQuiz.Size = new System.Drawing.Size(100, 25);
            this.btnAddQuiz.TabIndex = 4;
            this.btnAddQuiz.Text = "Add Quiz";
            this.btnAddQuiz.UseVisualStyleBackColor = true;
            this.btnAddQuiz.Click += new System.EventHandler(this.btnAddQuiz_Click);
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Location = new System.Drawing.Point(20, 60);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(63, 16);
            this.lblQuestion.TabIndex = 5;
            this.lblQuestion.Text = "Question:";
            // 
            // txtQuestion
            // 
            this.txtQuestion.Location = new System.Drawing.Point(120, 58);
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Size = new System.Drawing.Size(600, 22);
            this.txtQuestion.TabIndex = 6;
            // 
            // lblOptionA
            // 
            this.lblOptionA.AutoSize = true;
            this.lblOptionA.Location = new System.Drawing.Point(20, 100);
            this.lblOptionA.Name = "lblOptionA";
            this.lblOptionA.Size = new System.Drawing.Size(61, 16);
            this.lblOptionA.TabIndex = 7;
            this.lblOptionA.Text = "Option A:";
            // 
            // txtOptionA
            // 
            this.txtOptionA.Location = new System.Drawing.Point(120, 98);
            this.txtOptionA.Name = "txtOptionA";
            this.txtOptionA.Size = new System.Drawing.Size(200, 22);
            this.txtOptionA.TabIndex = 8;
            // 
            // lblOptionB
            // 
            this.lblOptionB.AutoSize = true;
            this.lblOptionB.Location = new System.Drawing.Point(350, 100);
            this.lblOptionB.Name = "lblOptionB";
            this.lblOptionB.Size = new System.Drawing.Size(61, 16);
            this.lblOptionB.TabIndex = 9;
            this.lblOptionB.Text = "Option B:";
            // 
            // txtOptionB
            // 
            this.txtOptionB.Location = new System.Drawing.Point(420, 98);
            this.txtOptionB.Name = "txtOptionB";
            this.txtOptionB.Size = new System.Drawing.Size(200, 22);
            this.txtOptionB.TabIndex = 10;
            // 
            // lblOptionC
            // 
            this.lblOptionC.AutoSize = true;
            this.lblOptionC.Location = new System.Drawing.Point(20, 140);
            this.lblOptionC.Name = "lblOptionC";
            this.lblOptionC.Size = new System.Drawing.Size(61, 16);
            this.lblOptionC.TabIndex = 11;
            this.lblOptionC.Text = "Option C:";
            // 
            // txtOptionC
            // 
            this.txtOptionC.Location = new System.Drawing.Point(120, 138);
            this.txtOptionC.Name = "txtOptionC";
            this.txtOptionC.Size = new System.Drawing.Size(200, 22);
            this.txtOptionC.TabIndex = 12;
            // 
            // lblOptionD
            // 
            this.lblOptionD.AutoSize = true;
            this.lblOptionD.Location = new System.Drawing.Point(350, 140);
            this.lblOptionD.Name = "lblOptionD";
            this.lblOptionD.Size = new System.Drawing.Size(62, 16);
            this.lblOptionD.TabIndex = 13;
            this.lblOptionD.Text = "Option D:";
            // 
            // txtOptionD
            // 
            this.txtOptionD.Location = new System.Drawing.Point(420, 138);
            this.txtOptionD.Name = "txtOptionD";
            this.txtOptionD.Size = new System.Drawing.Size(200, 22);
            this.txtOptionD.TabIndex = 14;
            // 
            // lblCorrectAnswer
            // 
            this.lblCorrectAnswer.AutoSize = true;
            this.lblCorrectAnswer.Location = new System.Drawing.Point(20, 180);
            this.lblCorrectAnswer.Name = "lblCorrectAnswer";
            this.lblCorrectAnswer.Size = new System.Drawing.Size(100, 16);
            this.lblCorrectAnswer.TabIndex = 15;
            this.lblCorrectAnswer.Text = "Correct Answer:";
            // 
            // cmbCorrectAnswer
            // 
            this.cmbCorrectAnswer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCorrectAnswer.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D"});
            this.cmbCorrectAnswer.Location = new System.Drawing.Point(140, 178);
            this.cmbCorrectAnswer.Name = "cmbCorrectAnswer";
            this.cmbCorrectAnswer.Size = new System.Drawing.Size(100, 24);
            this.cmbCorrectAnswer.TabIndex = 16;
            // 
            // btnAddQuestion
            // 
            this.btnAddQuestion.Location = new System.Drawing.Point(260, 175);
            this.btnAddQuestion.Name = "btnAddQuestion";
            this.btnAddQuestion.Size = new System.Drawing.Size(120, 27);
            this.btnAddQuestion.TabIndex = 17;
            this.btnAddQuestion.Text = "Add Question";
            this.btnAddQuestion.UseVisualStyleBackColor = true;
            this.btnAddQuestion.Click += new System.EventHandler(this.btnAddQuestion_Click);
            // 
            // dgvQuizzes
            // 
            this.dgvQuizzes.AllowUserToAddRows = false;
            this.dgvQuizzes.ColumnHeadersHeight = 29;
            this.dgvQuizzes.Location = new System.Drawing.Point(20, 220);
            this.dgvQuizzes.Name = "dgvQuizzes";
            this.dgvQuizzes.ReadOnly = true;
            this.dgvQuizzes.RowHeadersWidth = 51;
            this.dgvQuizzes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuizzes.Size = new System.Drawing.Size(740, 300);
            this.dgvQuizzes.TabIndex = 18;
            // 
            // CreateQuizForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Controls.Add(this.lblQuizName);
            this.Controls.Add(this.txtQuizName);
            this.Controls.Add(this.lblCourse);
            this.Controls.Add(this.cmbCourse);
            this.Controls.Add(this.btnAddQuiz);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.txtQuestion);
            this.Controls.Add(this.lblOptionA);
            this.Controls.Add(this.txtOptionA);
            this.Controls.Add(this.lblOptionB);
            this.Controls.Add(this.txtOptionB);
            this.Controls.Add(this.lblOptionC);
            this.Controls.Add(this.txtOptionC);
            this.Controls.Add(this.lblOptionD);
            this.Controls.Add(this.txtOptionD);
            this.Controls.Add(this.lblCorrectAnswer);
            this.Controls.Add(this.cmbCorrectAnswer);
            this.Controls.Add(this.btnAddQuestion);
            this.Controls.Add(this.dgvQuizzes);
            this.Name = "CreateQuizForm";
            this.Text = "Create Quiz";
            
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuizzes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
