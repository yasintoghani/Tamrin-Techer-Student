namespace University.Domain
{
    public class Teacher
    {
        public string FullName { get; set; }

        public Teacher(string fullName)
        {
            FullName = fullName;
        }
    }
}