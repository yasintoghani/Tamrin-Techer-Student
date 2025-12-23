using System.Collections.Generic;

namespace University.Domain
{
    public class CourseEvent
    {
        public string Code { get; set; }
        public string CourseName { get; set; }
        public Teacher Teacher { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();

        public CourseEvent(string code, string courseName, Teacher teacher)
        {
            Code = code;
            CourseName = courseName;
            Teacher = teacher;
        }

        public double? CalculateAverage()
        {
            double total = 0;
            int count = 0;
            foreach (var s in Students)
            {
                if (s.Grade.HasValue)
                {
                    total += s.Grade.Value;
                    count++;
                }
            }
            return count > 0 ? total / count : null;
        }
    }
}