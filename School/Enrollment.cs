using System;

namespace University.Domain
{
    public class Enrollment
    {
        public Course Course { get; set; }
        public double? Grade { get; set; }

        public Enrollment(Course course, double? grade = null)
        {
            Course = course;
            Grade = grade;
        }
    }
}