namespace LearningManagementSystem
{
    partial class loginUserCtl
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
            lblUserName = new Label();
            lblPassword = new Label();
            txtUsernameInput = new TextBox();
            txtPasswordInput = new TextBox();
            lvlSubmitLogin = new Label();
            SuspendLayout();
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(4, 18);
            lblUserName.Margin = new Padding(4, 0, 4, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(84, 21);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "Username:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(4, 54);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(79, 21);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password:";
            // 
            // txtUsernameInput
            // 
            txtUsernameInput.Location = new Point(124, 15);
            txtUsernameInput.Name = "txtUsernameInput";
            txtUsernameInput.Size = new Size(128, 29);
            txtUsernameInput.TabIndex = 2;
            // 
            // txtPasswordInput
            // 
            txtPasswordInput.Location = new Point(124, 51);
            txtPasswordInput.Name = "txtPasswordInput";
            txtPasswordInput.PasswordChar = '*';
            txtPasswordInput.Size = new Size(128, 29);
            txtPasswordInput.TabIndex = 3;
            // 
            // lvlSubmitLogin
            // 
            lvlSubmitLogin.AutoSize = true;
            lvlSubmitLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lvlSubmitLogin.Location = new Point(94, 101);
            lvlSubmitLogin.Name = "lvlSubmitLogin";
            lvlSubmitLogin.Size = new Size(58, 21);
            lvlSubmitLogin.TabIndex = 4;
            lvlSubmitLogin.Text = "Login!";
            lvlSubmitLogin.Click += lvlSubmitLogin_Click;
            // 
            // loginUserCtl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(lvlSubmitLogin);
            Controls.Add(txtPasswordInput);
            Controls.Add(txtUsernameInput);
            Controls.Add(lblPassword);
            Controls.Add(lblUserName);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "loginUserCtl";
            Size = new Size(270, 150);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUserName;
        private Label lblPassword;
        private TextBox txtUsernameInput;
        private TextBox txtPasswordInput;
        private Label lvlSubmitLogin;
    }
}
