namespace University.Domain
{
    public class Teacher
    {
        public string FullName { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();

        public Teacher(string fullName)
        {
            FullName = fullName;
        }
    }
}