using System;

namespace University.Domain
{
    public class Course
    {
        public string Name { get; set; }
        public int Units { get; set; }
        public Instructor Instructor { get; set; }

        public Course(string name, int units, Instructor instructor)
        {
            Name = name;
            Units = units;
            Instructor = instructor;
        }
    }
}