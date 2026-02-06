namespace LearningManagementSystem
{
    partial class LMSPage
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LMSPage));
            LeftSideNavBar = new MenuStrip();
            toolAddStdnt = new ToolStripMenuItem();
            toolDeleteStdnt = new ToolStripMenuItem();
            toolUpdateStdnt = new ToolStripMenuItem();
            toolSaveFile = new ToolStripMenuItem();
            saveEntireGrid = new ToolStripMenuItem();
            saveSelectedStudent = new ToolStripMenuItem();
            toolAbout = new ToolStripMenuItem();
            LMSPageDisplay = new Panel();
            LMSPageHeader = new Label();
            LeftSideNavBar.SuspendLayout();
            SuspendLayout();
            // 
            // LeftSideNavBar
            // 
            LeftSideNavBar.BackColor = Color.FromArgb(40, 100, 230);
            LeftSideNavBar.Dock = DockStyle.Left;
            LeftSideNavBar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LeftSideNavBar.GripStyle = ToolStripGripStyle.Visible;
            LeftSideNavBar.Items.AddRange(new ToolStripItem[] { toolAddStdnt, toolDeleteStdnt, toolUpdateStdnt, toolSaveFile, toolAbout });
            LeftSideNavBar.Location = new Point(0, 0);
            LeftSideNavBar.Name = "LeftSideNavBar";
            LeftSideNavBar.Size = new Size(148, 450);
            LeftSideNavBar.TabIndex = 0;
            LeftSideNavBar.Text = "LMS Navigation";
            // 
            // toolAddStdnt
            // 
            toolAddStdnt.Image = (Image)resources.GetObject("toolAddStdnt.Image");
            toolAddStdnt.Name = "toolAddStdnt";
            toolAddStdnt.Size = new Size(141, 25);
            toolAddStdnt.Text = "Add Student";
            toolAddStdnt.Click += toolAddStdnt_Click;
            // 
            // toolDeleteStdnt
            // 
            toolDeleteStdnt.Image = (Image)resources.GetObject("toolDeleteStdnt.Image");
            toolDeleteStdnt.Name = "toolDeleteStdnt";
            toolDeleteStdnt.Size = new Size(141, 25);
            toolDeleteStdnt.Text = "Delete Student";
            toolDeleteStdnt.Click += toolDeleteStdnt_Click;
            // 
            // toolUpdateStdnt
            // 
            toolUpdateStdnt.Image = (Image)resources.GetObject("toolUpdateStdnt.Image");
            toolUpdateStdnt.Name = "toolUpdateStdnt";
            toolUpdateStdnt.Size = new Size(141, 25);
            toolUpdateStdnt.Text = "Update Student";
            toolUpdateStdnt.Click += this.toolUpdateStdnt_Click;
            // 
            // toolSaveFile
            // 
            toolSaveFile.DropDownItems.AddRange(new ToolStripItem[] { saveEntireGrid, saveSelectedStudent });
            toolSaveFile.Image = (Image)resources.GetObject("toolSaveFile.Image");
            toolSaveFile.Name = "toolSaveFile";
            toolSaveFile.Size = new Size(141, 25);
            toolSaveFile.Text = "Save to File";
            // 
            // saveEntireGrid
            // 
            saveEntireGrid.Name = "saveEntireGrid";
            saveEntireGrid.Size = new Size(232, 26);
            saveEntireGrid.Text = "Save Entire Grid";
            saveEntireGrid.Click += saveEntireGrid_Click_1;
            // 
            // saveSelectedStudent
            // 
            saveSelectedStudent.Name = "saveSelectedStudent";
            saveSelectedStudent.Size = new Size(232, 26);
            saveSelectedStudent.Text = "Save Selected Student";
            saveSelectedStudent.Click += saveSelectedStudent_Click;
            // 
            // toolAbout
            // 
            toolAbout.Image = (Image)resources.GetObject("toolAbout.Image");
            toolAbout.Margin = new Padding(0, 300, 0, 0);
            toolAbout.Name = "toolAbout";
            toolAbout.Size = new Size(141, 25);
            toolAbout.Text = "About";
            // 
            // LMSPageDisplay
            // 
            LMSPageDisplay.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LMSPageDisplay.Location = new Point(175, 90);
            LMSPageDisplay.Name = "LMSPageDisplay";
            LMSPageDisplay.Size = new Size(615, 350);
            LMSPageDisplay.TabIndex = 2;
            // 
            // LMSPageHeader
            // 
            LMSPageHeader.AutoSize = true;
            LMSPageHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LMSPageHeader.Location = new Point(194, 23);
            LMSPageHeader.Name = "LMSPageHeader";
            LMSPageHeader.Size = new Size(573, 32);
            LMSPageHeader.TabIndex = 3;
            LMSPageHeader.Text = "Welcome to the Learning Management Platform!";
            // 
            // LMSPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LMSPageHeader);
            Controls.Add(LMSPageDisplay);
            Controls.Add(LeftSideNavBar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = LeftSideNavBar;
            Name = "LMSPage";
            Text = "LMSPage";
            LeftSideNavBar.ResumeLayout(false);
            LeftSideNavBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip LeftSideNavBar;
        private ToolStripMenuItem toolAddStdnt;
        private ToolStripMenuItem toolDeleteStdnt;
        private ToolStripMenuItem toolUpdateStdnt;
        private ToolStripMenuItem toolAbout;
        private ToolStripMenuItem toolSaveFile;
        private Panel LMSPageDisplay;
        private Label LMSPageHeader;
        private ToolStripMenuItem saveEntireGrid;
        private ToolStripMenuItem saveSelectedStudent;
    }
}