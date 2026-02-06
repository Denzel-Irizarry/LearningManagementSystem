using System;
using System.Collections.Generic;
using System.Text;

namespace LearningManagementSystem.Users
{
    internal abstract class Users
    {

        public static Random random = new Random();

        private string username = string.Empty;
        public string Username
        {
            get {  return username; }
            set
            {
                value = value.Trim();
                if (value.Length != 0 && !string.IsNullOrEmpty(value))
                {
                    username = value;
                }
                else
                    return;
            }
        }
        private string password =string.Empty;
        public string Password
        {
            get { return password; }
            set
            {
                password = value.Trim();
                if (password.Length != 0 && !string.IsNullOrEmpty(value))
                {
                    password = value;
                }
                else
                    return;
                
            }
        }
        public string FirstName { get; set;  }=string.Empty;
        public string LastName { get; set; }= string.Empty;
        public string Email { get; set; } = string.Empty;

        

    }
}
