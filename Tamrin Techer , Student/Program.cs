// تمرین سوم یاسین طوغانی
using System;
using System.Collections.Generic;
using University.Domain;

class Program
{
    static void Main(string[] args)
    {

        var teacher1 = new Teacher("Dr Rezaei");
        var teacher2 = new Teacher("Mohandes Kazemi");


        var event1 = new CourseEvent("C101", "Riazi 1", teacher1);
        event1.Students.Add(new Student("Ali Ahmadi", 15));
        event1.Students.Add(new Student("Sara Hosseini", 18));
        event1.Students.Add(new Student("Mehdi Karimi", 12));

        var event2 = new CourseEvent("C202", "BarnameNevisi Pishrafte", teacher2);
        event2.Students.Add(new Student("Narges Jafari", 17));
        event2.Students.Add(new Student("Reza Moradi", 19));

        var events = new List<CourseEvent> { event1, event2 };


        Console.WriteLine("List class ha:");
        foreach (var ev in events)
        {
            Console.WriteLine($"Code: {ev.Code} | Dars: {ev.CourseName} | Ostad: {ev.Teacher.FullName}");
        }


        Console.WriteLine("Lotfan code class ra vared konid:");
        string inputCode = Console.ReadLine()?.Trim();

        var courseEvent = events.Find(e => e.Code.Equals(inputCode, StringComparison.OrdinalIgnoreCase));

        if (courseEvent == null)
        {
            Console.WriteLine("Class peyda nashod.");
            return;
        }


        Console.WriteLine($"Code: {courseEvent.Code}");
        Console.WriteLine($"Dars: {courseEvent.CourseName}");
        Console.WriteLine($"Ostad: {courseEvent.Teacher.FullName}");
        Console.WriteLine("Daneshjooha:");

        foreach (var s in courseEvent.Students)
        {
            string gradeDisplay = s.Grade.HasValue ? s.Grade.Value.ToString("0.00") : "--";
            Console.WriteLine($"- {s.FullName} | Nomre: {gradeDisplay}");
        }

        var avg = courseEvent.CalculateAverage();
        string avgDisplay = avg.HasValue ? avg.Value.ToString("0.00") : "namashkhas";
        Console.WriteLine($"Moadel kol class: {avgDisplay}");
    }
}