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

    
    // Q06 Methood syntax
Console.WriteLine("\n Q06: Sections taught by Instructor EMP-2015-1000 in 2026-SPRING term \n");

var resultQ06 = db.AcademicTermList
    .Where(term => term.TermCode == "2026-SPRING")
    .SelectMany(term=> term.Sections)
    .Where(section => section.Instructors.
                    Any(instructor => instructor.Instructor.EmployeeNumber == "EMP-2015-1000" ))
    .Select(section => new
    {
        section.SectionCode,
        EnrolledStudents = section.Enrollments.Count(enrollment=>enrollment.EnrollmentStatus.Code == "ENROLLED"),
        Capacity = section.Capacity,
        WaitlistStudents = section.Enrollments.Count(enrollment=>enrollment.EnrollmentStatus.Code == "WAITLIST")
    });
    
    foreach (var section in resultQ06 ?? Enumerable.Empty<dynamic>())
    {
        Console.WriteLine($"{section.SectionCode}  {section.EnrolledStudents}/{section.Capacity}  ({(double)section.EnrolledStudents/section.Capacity:P0})  Waitlist {section.WaitlistStudents}");
    }





  // Q07 Method syntax
Console.WriteLine("\n CFO \n");

    var resultQ07 = db.PaymentMethodList
                .Select(PaymentMethod=> new
                {
                    PaymentMethod.Name,
                    TotalAmount=PaymentMethod.Payments.Sum(Payment=>Payment.Amount),
                    Largest = PaymentMethod.Payments.Max(payment=>payment.Amount)
                    
                }).OrderByDescending(PaymentMethod=>PaymentMethod.TotalAmount);
             
     foreach (var method in resultQ07)
{
    Console.WriteLine(
        $"{method.Name,-40} {method.TotalAmount:N0} EGP   largest {method.Largest:N0}"
    );
}
   
        


   // Q08 Method syntax
Console.WriteLine("\n DEPARTMENT SCHEDULER \n");

  var resultQ08 = db.InstructorList
            .Where(instructorProfile=> !instructorProfile.SectionAssignments.Any(
                  sectionassignment=> sectionassignment.Section.Term.TermCode=="2026-SPRING" 
                )
            )
            .Select(InstructorProfile=> new
            {
                InstructorProfile.Department.Code,
                Name=InstructorProfile.User.FirstName+ " "+InstructorProfile.User.LastName,
                InstructorProfile.AcademicTitle
                
            }) ;


foreach(var instructor in resultQ08)
{
    Console.WriteLine($"{instructor.Code} {instructor.Name} ({instructor.AcademicTitle})");
}



// Q09 Method syntax
Console.WriteLine("\n SEARCH PAGE \n");


var searchResults = db.DepartmentList
    .Where(department=> department.Name.Contains("data", StringComparison.OrdinalIgnoreCase))
    .Cast<object>()
    .Concat(db.ProgramList
    .Where(program =>program.Name.Contains("data", StringComparison.OrdinalIgnoreCase))
    .Cast<object>())
    .Concat(db.CourseList
    .Where(course=>course.Title.Contains("data", StringComparison.OrdinalIgnoreCase))
    .Cast<object>());

var coursesTab = searchResults.OfType<Course>();

System.Console.WriteLine($"{searchResults.Count()} results; Courses tab:");
foreach (var course in coursesTab)
{
    System.Console.WriteLine($"{course.Code} {course.Title}");
}




// Q10 Method syntax
Console.WriteLine("\n REGISTRAR \n");

var resultQ10 = db.AcademicTermList
    .Where(term => term.TermCode == "2026-SPRING")
    .SelectMany(term => term.Sections)
    .Where(section => section.Enrollments
        .Count(enrollment =>
            enrollment.EnrollmentStatus.Code == "ENROLLED") < section.Capacity)
    .Select(section => new
    {
        section.SectionCode,

        Enrollment = section.Enrollments
            .Where(enrollment =>
                enrollment.EnrollmentStatus.Code == "WAITLIST"
                && enrollment.WaitlistPosition.HasValue)
            .OrderBy(enrollment => enrollment.WaitlistPosition)
            .FirstOrDefault()
    });

foreach (var item in resultQ10)
{
    if (item.Enrollment != null)
    {
        Console.WriteLine(
            $"{item.SectionCode}: promote {item.Enrollment.Student.StudentNumber} (waitlist #{item.Enrollment.WaitlistPosition})");
    }
    else
    {
        Console.WriteLine($"{item.SectionCode}: No student in waitlist");
    }
}
