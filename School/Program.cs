// تمرین یک یاسین طوغانی
using System;
using System.Collections.Generic;
using University.Domain;


class Program
{

    static void Main(string[] args)
    {
        Console.WriteLine("Ali Ahmadi");
        Console.WriteLine("Mahdi Hosseini");
        Console.WriteLine("Hossein Karimi");
        Console.WriteLine("Mohammad Jafari");
        Console.WriteLine("Reza Moradi");

        var instructor1 = new Instructor("Dr Rezaei");
        var instructor2 = new Instructor("Mohandes Kazemi");


        var course1 = new Course("Riazi 1", 3, instructor1);
        var course2 = new Course("BarnameNevisi Pishrafte", 4, instructor2);


        var students = new List<Student>
        {
            new Student("Ali Ahmadi"),
            new Student("Sara Hosseini"),
            new Student("Mehdi Karimi"),
            new Student("Narges Jafari"),
            new Student("Reza Moradi")
        };


        students[0].Enrollments.Add(new Enrollment(course1, 15));
        students[0].Enrollments.Add(new Enrollment(course2, 18));

        students[1].Enrollments.Add(new Enrollment(course2, 12));
        students[1].Enrollments.Add(new Enrollment(course1, 14));


        Console.WriteLine("Lotfan name daneshjoo ra vared konid:");
        string inputName = Console.ReadLine()?.Trim();

        var student = students.Find(s => s.FullName.Equals(inputName, StringComparison.OrdinalIgnoreCase));

        if (student == null)
        {
            Console.WriteLine("Daneshjoo peyda nashod.");
            return;
        }


        Console.WriteLine($"Daneshjoo: {student.FullName}");
        Console.WriteLine("Doroos entekhabi:");

        double totalUnits = 0;
        double weightedSum = 0;

        foreach (var e in student.Enrollments)
        {
            string gradeDisplay = e.Grade.HasValue ? e.Grade.Value.ToString("0.00") : "--";
            Console.WriteLine($"- {e.Course.Name} ({e.Course.Units} vahed) | Ostad: {e.Course.Instructor.FullName} | Nomre: {gradeDisplay}");

            if (e.Grade.HasValue)
            {
                weightedSum += e.Grade.Value * e.Course.Units;
                totalUnits += e.Course.Units;
            }
        }

        string gpaDisplay = totalUnits > 0 ? (weightedSum / totalUnits).ToString("0.00") : "namashkhas";
        Console.WriteLine($"Moadel: {gpaDisplay}");
    }
}