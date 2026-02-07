using System;
using System.Collections.Generic;
using System.Text;

namespace LearningManagementSystem.Users
{
    internal class Students : Users
    {
        static int studentCount = 0;

        private int studentId = studentCount;
        public int StudentId { get { return studentId; } }
        private double gpa;
        public double GPA 
        {
            get { return gpa; }
            set
            {
                
                    if (value < 0 || value > 5)
                    {
                        return;
                    }
                    else
                    {
                        gpa = value;
                        
                    }
            }
        }
        private string letterGrade;
        public string LetterGrade
        {
            get { return letterGrade; }
            set
            {
                double GPA = double.Parse(value);
                if (GPA > 4.5)
                    letterGrade = "A+";
                else if (GPA > 3.9)
                    letterGrade = "A";
                else if (GPA > 2.9)
                    letterGrade = "B";
                else if (GPA > 1.9)
                    letterGrade = "C";
                else if (GPA > .9)
                    letterGrade = "D";
                else
                    letterGrade = "F";
            }
        }

        public Students(string firstName, string lastname, double gpaValue)
        {
            //autoincrement for every student
            studentCount++;
            this.studentId = studentCount;
            
            
            int randomthree = random.Next(0, 4);
            FirstName = firstName;
            LastName = lastname;
            GPA = gpaValue;
            LetterGrade = gpaValue.ToString();
            

            //auto mate the username and password generation 
            //the company should use standardized email so the info would go to their email
            Username = firstName.Substring(0, 1) + lastname.Trim()+ random.Next(0, 101);
            Password = firstName.Trim().Substring(0, randomthree) + lastname.Trim().Substring(0, randomthree) + randomthree;
            Email = firstName.Trim() + "." + lastname.Trim() + "@lms.com";

        }
        public Students(string firstName, string lastname)
        {
            //autoincrement for every student
            studentCount++;
            this.studentId = studentCount;


            int randomthree = random.Next(0, 4);
            FirstName = firstName;
            LastName = lastname;

            //auto mate the username and password generation 
            //the company should use standardized email so the info would go to their email
            Username = firstName.Substring(0, 1) + lastname.Trim() + random.Next(0, 101);
            Password = firstName.Trim().Substring(0, randomthree) + lastname.Trim().Substring(0, randomthree);
            Email = firstName.Trim() + "." + lastname.Trim() + "@lms.com";
        }
    }
}
