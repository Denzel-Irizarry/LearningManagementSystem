using System;
using System.Collections.Generic;
using System.Text;
using LearningManagementSystem.LMS;

namespace LearningManagementSystem.CustomExceptions
{
    public  class InvalidStudentNameException : Exception
    {
        public InvalidStudentNameException()
        {
        }

        public InvalidStudentNameException(string? message) : base(message)
        {
        }
    }
}
