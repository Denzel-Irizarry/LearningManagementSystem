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
            var userLoginInput = txtUsernameInput.Text;
            var paswdLoginInput = txtPasswordInput.Text;

            /*
             * place holder to verify text here/logic
             * if username/password is in teacher, student, or admin
             */

            //sending the
            ActionRequested?.Invoke(this, "LogIn");

            //clear input after sending 
            txtUsernameInput.Clear();
            txtPasswordInput.Clear();
        }
    }
}
