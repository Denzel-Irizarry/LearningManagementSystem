using System;
using System.Collections.Generic;
using System.Text;

namespace LearningManagementSystem.Users
{
    internal class Admin:Users
    {
        static int adminCount = 0;

        private int adminID = adminCount;
        public int TeacherID { get { return adminID; } }

        public Admin(string firstName, string lastname)
        {
            //auto increment for every teacher
            adminCount++;
            this.adminID = adminCount;


            FirstName = firstName;
            LastName = lastname;

            Username = firstName;
            Password = "Admin";
            Email = firstName.Trim() + "." + lastname.Trim() + "@lms.com";
        }
    }
}
