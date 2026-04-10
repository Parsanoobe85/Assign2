using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Assignment2
{
    internal class Student
    {
        public static int IdGenerator = 0;
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Email { get; set; }

        public Student(string name, string email)
        {
            this.Id = IdGenerator++;
            this.Name = name;
            this.Email = email;
        }

        public override string ToString()
        {
            return $"Student ID: {Id}\n" +
                   $"Student Name: {Name}\n" +
                   $"Student Email: {Email}\n" +
                   $"------------------------\n";
        }
    }
}
