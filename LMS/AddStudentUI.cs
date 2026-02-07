using LearningManagementSystem.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LearningManagementSystem.CustomExceptions;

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
            try
            {
                if (string.IsNullOrEmpty(txtFistName.Text) || string.IsNullOrEmpty(txtLastName.Text))
                {
                    string firstName = "Invalid First Name";
                    throw new InvalidStudentNameException($"{firstName}");
                }
                else if (string.IsNullOrEmpty(txtLastName.Text))
                {
                    string lastName = "Invalid Last Name";
                    throw new InvalidStudentNameException($"{lastName}");
                }
                else
                {
                    double.TryParse(txtGPA.Text, out double value);
                    if(value < 0 || value > 4.5)
                    {
                        MessageBox.Show("Invalid GPA input");
                        txtFistName.Clear();
                        txtLastName.Clear();
                        txtGPA.Clear();
                        return;
                    }
                    Students newStudent = new Students(txtFistName.Text, txtLastName.Text, value);
                    Data.students.Add(newStudent);
                }
            }
            catch(InvalidStudentNameException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR: {ex.Message}", "ERROR!");

            }
            finally
            {
                //this will return to showing student data again after failure
                studentSubmitted?.Invoke(this, EventArgs.Empty);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            //no data is added but event is sent to event handler in LMSPage to refesh window to current students
            studentSubmitted?.Invoke(this, EventArgs.Empty);
        }

       
    }

}
