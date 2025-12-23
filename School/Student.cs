using System;
using System.Collections.Generic;

namespace University.Domain
{
    public class Student
    {
        public string FullName { get; set; }
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public Student(string fullName)
        {
            FullName = fullName;
        }
    }
}