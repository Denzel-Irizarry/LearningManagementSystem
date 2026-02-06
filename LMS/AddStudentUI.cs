using LearningManagementSystem.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LearningManagementSystem.LMS
{
    public partial class AddStudentUI : UserControl
    {
        //public event to fire back to LMSPage
        public event EventHandler? studentSubmitted;
        public AddStudentUI()
        {
            InitializeComponent();
        }

        private void txtGPA_Validating(object sender, CancelEventArgs e)
        {
            if (txtGPA.TextLength != 0)
            {
                double value;
                if (!double.TryParse(txtGPA.Text, out value))
                {
                    MessageBox.Show("Please enter a valid GPA");
                    e.Cancel = true;
                    txtGPA.Clear();
                }
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            double.TryParse(txtGPA.Text, out double value);
            Students newStudent = new Students(txtFistName.Text, txtLastName.Text, value);
            Data.students.Add(newStudent);

            studentSubmitted?.Invoke(this, EventArgs.Empty);
            
        }
        

    }

}
