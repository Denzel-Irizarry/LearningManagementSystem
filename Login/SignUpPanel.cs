using LearningManagementSystem.LMS;
using LearningManagementSystem.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LearningManagementSystem
{
    public partial class SignUpUserCtl : UserControl
    {
        enum UserType
        {
            Teacher = 1,
            Student = 2,
            Admin = 3
        }

        public SignUpUserCtl()
        {
            InitializeComponent();
        }

        private void lblSubmit_Click(object sender, EventArgs e)
        {
            try { 
            string firstName = txtFirstName.Text;
            string lastName = txtLastName.Text;

            //get index
            int typeNumber = comboUserType.SelectedIndex;

            //if teacher/student/admin/ else
            if (typeNumber == 0)
            {
                AddTeacher(firstName, lastName);
                MessageBox.Show("New Teacher added, return to login", "Teacher");
            } 
            else if(typeNumber == 1)
            {
                AddStudent(firstName, lastName);
                MessageBox.Show("New Student added, return to login", "Student");
            }   
            else if (typeNumber == 2)
            {
                AddAdmin(firstName, lastName);
                MessageBox.Show("New Admin added, return to login", "Admin");
            } 
            else
            {
                MessageBox.Show("No user type added, please select a valid user.", "No user");
                txtFirstName.Clear(); 
                txtLastName.Clear();
                comboUserType.SelectedIndex = -1;

            }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"ERROR: {ex.Message}");
            }
            catch(Exception ex)
            {
                MessageBox.Show($"ERROR: {ex.Message}");
            }



        }

        private void SignUpUserCtl_Load(object sender, EventArgs e)
        {
            comboUserType.DataSource = Enum.GetValues(typeof(UserType));
        }

        public void AddTeacher(string firstName, string lastName)
        {
            Teacher newTeacher = new Teacher(firstName, lastName);
            Data.teachers.Add(newTeacher);
        }
        public void AddStudent(string firstName, string lastName)
        {
            Students newStudent = new Students(firstName, lastName);
            Data.students.Add(newStudent);

        }
        private void AddAdmin(string firstName, string lastName)
        {
            Admin newAdmin = new Admin(firstName, lastName);
            Data.admins.Add(newAdmin);
        }
        
    }
    
}
