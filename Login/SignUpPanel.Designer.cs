namespace LearningManagementSystem
{
    partial class SignUpUserCtl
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
            lblUserType = new Label();
            lblSubmit = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            comboUserType = new ComboBox();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(0, 17);
            lblFirstName.Margin = new Padding(4, 0, 4, 0);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(89, 21);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(0, 54);
            lblLastName.Margin = new Padding(4, 0, 4, 0);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(87, 21);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Last Name:";
            // 
            // lblUserType
            // 
            lblUserType.AutoSize = true;
            lblUserType.Location = new Point(4, 91);
            lblUserType.Margin = new Padding(4, 0, 4, 0);
            lblUserType.Name = "lblUserType";
            lblUserType.Size = new Size(81, 21);
            lblUserType.TabIndex = 2;
            lblUserType.Text = "User Type:";
            // 
            // lblSubmit
            // 
            lblSubmit.AutoSize = true;
            lblSubmit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubmit.Location = new Point(91, 121);
            lblSubmit.Margin = new Padding(4, 0, 4, 0);
            lblSubmit.Name = "lblSubmit";
            lblSubmit.Size = new Size(75, 21);
            lblSubmit.TabIndex = 3;
            lblSubmit.Text = "Sign Up!";
            lblSubmit.Click += lblSubmit_Click;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(109, 14);
            txtFirstName.Margin = new Padding(4);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(157, 29);
            txtFirstName.TabIndex = 4;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(109, 51);
            txtLastName.Margin = new Padding(4);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(157, 29);
            txtLastName.TabIndex = 5;
            // 
            // comboUserType
            // 
            comboUserType.FormattingEnabled = true;
            comboUserType.Location = new Point(109, 89);
            comboUserType.Name = "comboUserType";
            comboUserType.Size = new Size(157, 29);
            comboUserType.TabIndex = 6;
            // 
            // SignUpUserCtl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(comboUserType);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblSubmit);
            Controls.Add(lblUserType);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "SignUpUserCtl";
            Size = new Size(270, 150);
            Load += SignUpUserCtl_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirstName;
        private Label lblLastName;
        private Label lblUserType;
        private Label lblSubmit;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox comboUserType;
    }
}
