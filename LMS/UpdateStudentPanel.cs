using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LearningManagementSystem.LMS
{
    public partial class UpdateStudent : UserControl
    {
        public event EventHandler? SubmitUpdate;
        public UpdateStudent()
        {
            InitializeComponent();
            
        }
        private void UpdateStudent_Load(object sender, EventArgs e)
        {
            this.Show();
        }


    }
}
