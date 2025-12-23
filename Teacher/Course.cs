namespace University.Domain
{
    public class Course
    {
        public string Name { get; set; }
        public string Time { get; set; }   
        public string Classroom { get; set; } 

        public Course(string name, string time, string classroom)
        {
            Name = name;
            Time = time;
            Classroom = classroom;
        }
    }
}