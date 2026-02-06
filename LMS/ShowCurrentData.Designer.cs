namespace LearningManagementSystem.LMS
{
    partial class ShowCurrentDataUI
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
            GridCurrentStudents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)GridCurrentStudents).BeginInit();
            SuspendLayout();
            // 
            // GridCurrentStudents
            // 
            GridCurrentStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GridCurrentStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            GridCurrentStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GridCurrentStudents.Location = new Point(0, 0);
            GridCurrentStudents.MultiSelect = false;
            GridCurrentStudents.Name = "GridCurrentStudents";
            GridCurrentStudents.Size = new Size(615, 350);
            GridCurrentStudents.TabIndex = 0;
            // 
            // ShowCurrentDataUI
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(GridCurrentStudents);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "ShowCurrentDataUI";
            Size = new Size(615, 350);
            Load += ShowCurrentDataUI_Load;
            ((System.ComponentModel.ISupportInitialize)GridCurrentStudents).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView GridCurrentStudents;
    }
}
