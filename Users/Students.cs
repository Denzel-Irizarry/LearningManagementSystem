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
                if (GPA > 4.5)
                    LetterGrade = "A+";
                else if (GPA > 3.9)
                    LetterGrade = "A";
                else if (GPA > 2.9)
                    LetterGrade = "B";
                else if (GPA > 1.9)
                    LetterGrade = "C";
                else if (GPA > .9)
                    LetterGrade = "D";
                else
                    LetterGrade = "F";
            }
        }

        public Students(string firstName, string lastname, double gPa)
        {
            //autoincrement for every student
            studentCount++;
            this.studentId = studentCount;
            
            
            int randomthree = random.Next(0, 4);
            FirstName = firstName;
            LastName = lastname;
            GPA = gPa;
            

            Username = firstName.Substring(0, 1) + lastname.Trim()+ random.Next(0, 101);
            Password = firstName.Trim().Substring(0, randomthree) + lastname.Trim().Substring(0, randomthree);
            Email = firstName.Trim() + "." + lastname.Trim() + "@lms.com";

        }
    }
}
