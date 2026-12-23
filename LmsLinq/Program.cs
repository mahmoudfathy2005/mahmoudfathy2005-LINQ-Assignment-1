using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


// Q01 
// Method syntax
var today = new DateTime(2026, 3, 15);

var resultQ01 = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025
            && (student.User.LastLoginAtUtc== null
             || student.User.LastLoginAtUtc<= today.AddDays(-30)))
    .OrderBy(student=> student.User.LastLoginAtUtc.HasValue) // false (null) first, true (has value) last
    .ThenBy(student=> student.User.LastLoginAtUtc) // nulls first, then ascending
    .ThenBy(student=> student.StudentNumber)
    .Select(student=> new
    {
        student.StudentNumber,
        Name = student.User.FirstName + " " + student.User.LastName,
        LastLoginAtUtc = student.User.LastLoginAtUtc.HasValue ? 
                                    student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd") : "Never"
    })
    ;

    foreach (var student in resultQ01)
{
    Console.WriteLine($"{student.StudentNumber} {student.Name}   last login: {student.LastLoginAtUtc}");
}

// query syntax
var resultQ01q = from student in db.StudentList
    where  student.AdmissionDate.Year == 2025
        && (student.User.LastLoginAtUtc== null
         || student.User.LastLoginAtUtc<= today.AddDays(-30))
         orderby student.User.LastLoginAtUtc.HasValue ,student.User.LastLoginAtUtc,student.StudentNumber
         select new
         {
            student.StudentNumber,
            Name = student.User.FirstName + " " + student.User.LastName,
            LastLoginAtUtc = student.User.LastLoginAtUtc.HasValue ? 
                                        student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd") : "Never"
         };
         
 foreach (var student in resultQ01q)
{
    Console.WriteLine($"{student.StudentNumber} {student.Name}   last login: {student.LastLoginAtUtc}");
}




// Q02
// Method syntax

var resultQ02 = db.CourseList
    .Where(course => course.Code == "CS101")
    .Select(course => new
    {
        course.Code,

        FirstModule = course.Modules
            .OrderBy(module => module.SortOrder)
            .Select(module => new
            {
                module.SortOrder,

                Lessons = module.Lessons
                    .OrderBy(lesson => lesson.SortOrder)
                    .Select(lesson => new
                    {
                        lesson.SortOrder,
                        lesson.Title,
                        lesson.EstimatedMinutes
                    })
                    .ToList(),

                TotalMinutes = module.Lessons
                    .Sum(lesson => (int?)lesson.EstimatedMinutes ?? 0) 
            })
            .FirstOrDefault()
    })
    .FirstOrDefault();


   
   foreach (var lesson in resultQ02?.FirstModule?.Lessons ?? Enumerable.Empty<dynamic>())
   {
       Console.WriteLine($" {lesson.Title} ({lesson.EstimatedMinutes} min)");
   }
    Console.WriteLine($"  Total Estimated Minutes: {resultQ02?.FirstModule?.TotalMinutes ?? 0}");

// query syntax
    
    var resultQ02q = (from course in db.CourseList
                        where course.Code == "CS101"
                        select new
                        {
                            FirstModule = (from module in course.Modules 
                                             orderby module.SortOrder
                                                select new
                                                {
                                                    Lessons = from lesson in module.Lessons
                                                    orderby lesson.SortOrder
                                                    select new 
                                                    {
                                                        
                                                        lesson.Title,
                                                        lesson.EstimatedMinutes
                                                    },
                                                    TotalMinutes = module.Lessons.Sum(lesson => (int?)lesson.EstimatedMinutes ?? 0)
                                                }).FirstOrDefault()
                        }).FirstOrDefault();


    foreach (var lesson in resultQ02q?.FirstModule?.Lessons ?? Enumerable.Empty<dynamic>())
   {
       Console.WriteLine($" {lesson.Title} ({lesson.EstimatedMinutes} min)");
   }
    Console.WriteLine($"  Total Estimated Minutes: {resultQ02q?.FirstModule?.TotalMinutes ?? 0}");



// Q03 Method syntax
Console.WriteLine("\n Q03: Sections with no Students in 2026-SPRING term \n");

var resultQ03 = db.AcademicTermList
    .Where(term => term.TermCode == "2026-SPRING")
    .SelectMany(term => term.Sections)
    .Where(section => !section.Enrollments.Any())
    .Select(section => new
    {
        section.SectionCode,
        section.Capacity,
        section.Course.Title
    })
    .ToList();

    
        foreach (var section in resultQ03 ?? Enumerable.Empty<dynamic>())
        {
            Console.WriteLine($" {section.SectionCode}  {section.Title} (Capacity {section.Capacity})");
        }
    


// Q04 Method syntax
Console.WriteLine("\n Q04: First 5 Instructors in SE department \n");

var resultQ04 = db.DepartmentList
        .Where(department => department.Code == "SE")
        .Select(department => new
        {
           Instructors = department.Instructors
                .Select(instructor=> new
                {
                    instructor.HireDate,
                    instructor.AcademicTitle,
                    Name = instructor.User.FirstName + " " + instructor.User.LastName,
                }
                
                ).OrderBy(instructor => instructor.HireDate).Take(5).ToList()
        }).FirstOrDefault();


        
            foreach (var instructor in resultQ04?.Instructors ?? Enumerable.Empty<dynamic>())
            {
                Console.WriteLine($" (HireDate: {instructor.HireDate:yyyy-MM-dd}) {instructor.Name},  {instructor.AcademicTitle}");
            }
        

    // Q05 Method syntax
Console.WriteLine("\n Q05: Schedule for Student S202500108 in 2026-SPRING term \n");

var resultQ05 = db.AcademicTermList
    .Where(term => term.TermCode == "2026-SPRING")
    .SelectMany(term => term.Sections)
    .Where(section => section.Enrollments
            .Any(enrollment => enrollment.Student.StudentNumber == "S202500108" && enrollment.EnrollmentStatus.Code == "ENROLLED"))
    .SelectMany( section => section.MeetingSlots ,(section, meetingSlot)=> new
    {
        meetingSlot.DayCode,
        section.SectionCode,
        meetingSlot.StartTime,
        meetingSlot.EndTime,
        section.Course.Title,
        section.Location
    }).OrderBy(meeting => "SMTWRF".IndexOf(meeting.DayCode)).ThenBy(meeting => meeting.StartTime);


    foreach (var meeting in resultQ05 ?? Enumerable.Empty<dynamic>())
    {
        Console.WriteLine($"{meeting.DayCode} {meeting.StartTime:HH:mm}-{meeting.EndTime:HH:mm} {meeting.SectionCode}  {meeting.Title} @ {meeting.Location}");
    }  

     
    
    
    

    

    
       