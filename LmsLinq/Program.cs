using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


// gpa > 2


// selectMany => allow projection
// source => studentProfile
// target => ernrollments
// var names = db.DepartmentList
//     .Where(d => d.Code == "CS")
//     .SelectMany(d => d.Courses)
//     .SelectMany(c => c.Sections)
//     .Where(s => s.Term.TermCode == "2026-SPRING")
//     .SelectMany(s => s.Instructors)
//     .Select(t => t.Instructor.User.FirstName)
//     .Distinct()
//     .ToList();

// Console.WriteLine($"Number of instructors: {names.Count}");

// foreach (var name in names)
// {
//     Console.WriteLine(name);
// }


var result = db.EnrollmentList
    .GroupBy(e => e.StudentId)
    .Where(g => g.Count() > 5);

foreach (var group in result)
{
    Console.WriteLine(
        $"StudentProfileId: {group.Key}, Count: {group.Count()}");

    foreach (var enrollment in group)
    {
        Console.WriteLine(
            $"  EnrollmentId: {enrollment.Id}, SectionId: {enrollment.SectionId}");
    }
}
    
