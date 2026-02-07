namespace LearningManagementSystem.LMS
{
    partial class AddStudentUI
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFirstName = new Label();
            lblLastName = new Label();
            lblAddGPA = new Label();
            txtFistName = new TextBox();
            txtLastName = new TextBox();
            txtGPA = new TextBox();
            btnAddStudent = new Button();
            btnReturn = new Button();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(88, 44);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(89, 21);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(88, 80);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(87, 21);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Last Name:";
            // 
            // lblAddGPA
            // 
            lblAddGPA.AutoSize = true;
            lblAddGPA.Location = new Point(88, 119);
            lblAddGPA.Name = "lblAddGPA";
            lblAddGPA.Size = new Size(99, 21);
            lblAddGPA.TabIndex = 2;
            lblAddGPA.Text = "Current GPA:";
            // 
            // txtFistName
            // 
            txtFistName.Location = new Point(368, 36);
            txtFistName.Name = "txtFistName";
            txtFistName.Size = new Size(161, 29);
            txtFistName.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(368, 72);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(161, 29);
            txtLastName.TabIndex = 4;
            // 
            // txtGPA
            // 
            txtGPA.Location = new Point(368, 111);
            txtGPA.Name = "txtGPA";
            txtGPA.Size = new Size(161, 29);
            txtGPA.TabIndex = 5;
            txtGPA.Validating += txtGPA_Validating;
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(130, 205);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(141, 60);
            btnAddStudent.TabIndex = 6;
            btnAddStudent.Text = "Add New Student!";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(342, 205);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(141, 60);
            btnReturn.TabIndex = 7;
            btnReturn.Text = "Return Menu";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // AddStudentUI
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnReturn);
            Controls.Add(btnAddStudent);
            Controls.Add(txtGPA);
            Controls.Add(txtLastName);
            Controls.Add(txtFistName);
            Controls.Add(lblAddGPA);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "AddStudentUI";
            Size = new Size(615, 350);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirstName;
        private Label lblLastName;
        private Label lblAddGPA;
        private TextBox txtFistName;
        private TextBox txtLastName;
        private TextBox txtGPA;
        private Button btnAddStudent;
        private Button btnReturn;
    }
}
