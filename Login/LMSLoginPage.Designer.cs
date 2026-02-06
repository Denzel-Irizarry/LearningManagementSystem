namespace LearningManagementSystem
{
    partial class LMSLoginPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LMSLoginPage));
            lvlWelcomeHeader = new Label();
            loginPagePanel = new Panel();
            stripLogin_Signup = new ToolStrip();
            stripLogin = new ToolStripButton();
            stripSignUp = new ToolStripButton();
            stripLogin_Signup.SuspendLayout();
            SuspendLayout();
            // 
            // lvlWelcomeHeader
            // 
            lvlWelcomeHeader.AutoSize = true;
            lvlWelcomeHeader.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lvlWelcomeHeader.Location = new Point(125, 66);
            lvlWelcomeHeader.Name = "lvlWelcomeHeader";
            lvlWelcomeHeader.Size = new Size(530, 37);
            lvlWelcomeHeader.TabIndex = 0;
            lvlWelcomeHeader.Text = "Welcome to Student Management Platform";
            // 
            // loginPagePanel
            // 
            loginPagePanel.BackColor = SystemColors.ControlLightLight;
            loginPagePanel.BorderStyle = BorderStyle.FixedSingle;
            loginPagePanel.Location = new Point(255, 161);
            loginPagePanel.Name = "loginPagePanel";
            loginPagePanel.Size = new Size(270, 150);
            loginPagePanel.TabIndex = 1;
            // 
            // stripLogin_Signup
            // 
            stripLogin_Signup.AutoSize = false;
            stripLogin_Signup.BackColor = SystemColors.HotTrack;
            stripLogin_Signup.Dock = DockStyle.None;
            stripLogin_Signup.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            stripLogin_Signup.Items.AddRange(new ToolStripItem[] { stripLogin, stripSignUp });
            stripLogin_Signup.Location = new Point(255, 133);
            stripLogin_Signup.Name = "stripLogin_Signup";
            stripLogin_Signup.Size = new Size(270, 32);
            stripLogin_Signup.TabIndex = 2;
            stripLogin_Signup.Text = "login_signup";
            // 
            // stripLogin
            // 
            stripLogin.AutoSize = false;
            stripLogin.DisplayStyle = ToolStripItemDisplayStyle.Text;
            stripLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            stripLogin.Image = (Image)resources.GetObject("stripLogin.Image");
            stripLogin.ImageTransparentColor = Color.Magenta;
            stripLogin.Name = "stripLogin";
            stripLogin.Size = new Size(115, 30);
            stripLogin.Text = "Login";
            stripLogin.Click += stripLogin_Click;
            // 
            // stripSignUp
            // 
            stripSignUp.AutoSize = false;
            stripSignUp.DisplayStyle = ToolStripItemDisplayStyle.Text;
            stripSignUp.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            stripSignUp.Image = (Image)resources.GetObject("stripSignUp.Image");
            stripSignUp.ImageTransparentColor = Color.Magenta;
            stripSignUp.Name = "stripSignUp";
            stripSignUp.Size = new Size(115, 30);
            stripSignUp.Text = "Sign Up";
            stripSignUp.Click += stripSignUp_Click;
            // 
            // LMSLoginPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 450);
            Controls.Add(stripLogin_Signup);
            Controls.Add(loginPagePanel);
            Controls.Add(lvlWelcomeHeader);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(500, 300);
            Name = "LMSLoginPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Welcome!";
            stripLogin_Signup.ResumeLayout(false);
            stripLogin_Signup.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lvlWelcomeHeader;
        private Panel loginPagePanel;
        private ToolStrip stripLogin_Signup;
        private ToolStripButton stripLogin;
        private ToolStripButton stripSignUp;
    }
}
