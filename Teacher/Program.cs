// تمرین دوم یاسین طوغانی
using System;
using System.Collections.Generic;
using University.Domain;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Dr Rezaei");
        Console.WriteLine("Mohandes Kazemi");

        var teacher1 = new Teacher("Dr Rezaei");
        var teacher2 = new Teacher("Mohandes Kazemi");


        teacher1.Courses.Add(new Course("Riazi 1", "Saturday 10:00", "Class 101"));
        teacher1.Courses.Add(new Course("Riazi 2", "Monday 14:00", "Class 102"));

        teacher2.Courses.Add(new Course("BarnameNevisi Pishrafte", "Tuesday 09:00", "Lab 201"));
        teacher2.Courses.Add(new Course("Algorithm", "Wednesday 11:00", "Class 202"));


        var teachers = new List<Teacher> { teacher1, teacher2 };


        Console.WriteLine("Lotfan name ostad ra vared konid:");
        string inputName = Console.ReadLine()?.Trim();


        var teacher = teachers.Find(t => t.FullName.Equals(inputName, StringComparison.OrdinalIgnoreCase));

        if (teacher == null)
        {
            Console.WriteLine("Ostad peyda nashod.");
            return;
        }


        Console.WriteLine($"Ostad: {teacher.FullName}");
        Console.WriteLine("Doroos ke araye midahad:");

        foreach (var c in teacher.Courses)
        {
            Console.WriteLine($"- {c.Name} | Saat: {c.Time} | Kelas: {c.Classroom}");
        }
    }
}