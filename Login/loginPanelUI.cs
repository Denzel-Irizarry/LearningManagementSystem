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

    public partial class loginUserCtl : UserControl
    {
        //instantiate event handler
        public event EventHandler<string> ActionRequested;
        public loginUserCtl()
        {
            InitializeComponent();
        }

        private void lvlSubmitLogin_Click(object sender, EventArgs e)
        {
            //instantiate variables needed for verification of user input
            var userLoginInput = txtUsernameInput.Text;
            var paswdLoginInput = txtPasswordInput.Text;
            bool loginSuccess = false;
            
            //checks to see if a student is signing in 
            foreach(Students student in Data.students)
            {
                if(student.Username == userLoginInput && student.Password == paswdLoginInput)
                {
                    loginSuccess = true; 
                    break; 
                }
            }

            //checks to see if a teacher is singing in
            foreach(Teacher teacher in Data.teachers)
            {
                if(teacher.Username == userLoginInput && teacher.Password == paswdLoginInput)
                {
                    loginSuccess = true;
                    break;
                }
            }
            //checks to see if an admin is signing in 
            foreach(Admin admin in Data.admins)
            {
                if(admin.Username == userLoginInput && admin.Password == paswdLoginInput)
                {
                    loginSuccess = true;
                    break;
                }
            }


            if (loginSuccess = true)
            {
                //firing signal to login and change screen
                ActionRequested?.Invoke(this, "LogIn");
            }
            else
            {
                MessageBox.Show("Invalid username or password", "Try again");
            }
            
            //clear input after sending 
            txtUsernameInput.Clear();
            txtPasswordInput.Clear();
        }
    }
}
