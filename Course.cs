using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;

namespace Assignment2
{
    internal class Course
    {
        public static int IdGenerator = 0;
        public int CourseID {  get; set; }
        public string CourseName { get; set; }
        public int CreditHours { get; set; }

        public Course(string courseName, int creditHours)
        {
            this.CourseID = IdGenerator++;
            this.CourseName = courseName;
            this.CreditHours = creditHours;
        }

        public override string ToString()
        {
            return $"Course ID: {CourseID}\n" +
                   $"Course Name: {CourseName}\n" +
                   $"Course Credit Hours: {CreditHours}\n" +
                   $"-----------------------------------\n";
        }
    }
}
