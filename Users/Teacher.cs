using System;
using System.Collections.Generic;
using System.Text;

namespace LearningManagementSystem.Users
{
    internal class Teacher:Users
    {
        static int teacherCount = 0;
        
        private int teacherID = teacherCount;
        public int TeacherID { get { return teacherID; } }

        public Teacher(string firstName, string lastname)
        {
            //auto increment for every teacher
            teacherCount++;
            this.teacherID = teacherCount;

            int randomthree = random.Next(0, 4);
            FirstName = firstName;
            LastName = lastname;

            Username = firstName.Substring(0, 1) + lastname.Trim();
            Password = firstName.Trim().Substring(0, randomthree) + lastname.Trim().Substring(0, randomthree) + random.Next(0,100);
            Email = firstName.Trim() + "." + lastname.Trim() + "@lms.com";
        }

    }
}
