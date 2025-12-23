using System;

namespace University.Domain
{
    public class Instructor
    {
        public string FullName { get; set; }

        public Instructor(string fullName)
        {
            FullName = fullName;
        }
    }
}