using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2
{
    internal class College
    {
        public List<Student> Students {  get; set; }
        public List<Course> Courses { get; set; }
        public bool[,] Registration { get; set; }

        public College(List<Student> students, List<Course> courses)
        {
            this.Students = students;
            this.Courses = courses;
            this.Registration = new bool[Students.Count, Courses.Count];
        }

        public void RegisterStudentToCourse(int SID, int CID)
        {

        }
    }
}
