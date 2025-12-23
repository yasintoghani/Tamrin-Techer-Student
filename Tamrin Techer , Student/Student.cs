namespace University.Domain
{
    public class Student
    {
        public string FullName { get; set; }
        public double? Grade { get; set; }

        public Student(string fullName, double? grade = null)
        {
            FullName = fullName;
            Grade = grade;
        }
    }
}