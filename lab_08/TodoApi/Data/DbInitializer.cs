using TodoApi.Models;

namespace TodoApi.Data;

public static class DbInitializer
{
    public static void Initialize(SchoolContext context)
    {
        if (context.Students.Any()) return;

        var students = new Student[]
        {
            new Student { FirstMidName = "Carson", LastName = "Alexander", EnrollmentDate = DateTime.Parse("2016-09-01") },
            new Student { FirstMidName = "Meredith", LastName = "Alonso", EnrollmentDate = DateTime.Parse("2018-09-01") },
            new Student { FirstMidName = "Arturo", LastName = "Anand", EnrollmentDate = DateTime.Parse("2019-09-01") },
            new Student { FirstMidName = "Gytis", LastName = "Barzdukas", EnrollmentDate = DateTime.Parse("2018-09-01") },
            new Student { FirstMidName = "Yan", LastName = "Li", EnrollmentDate = DateTime.Parse("2018-09-01") },
            new Student { FirstMidName = "Peggy", LastName = "Justice", EnrollmentDate = DateTime.Parse("2017-09-01") },
            new Student { FirstMidName = "Laura", LastName = "Norman", EnrollmentDate = DateTime.Parse("2019-09-01") },
            new Student { FirstMidName = "Nino", LastName = "Olivetto", EnrollmentDate = DateTime.Parse("2011-09-01") }
        };
        context.Students.AddRange(students);
        context.SaveChanges();

        var instructors = new Instructor[]
        {
            new Instructor { FirstMidName = "Kim", LastName = "Abercrombie", HireDate = DateTime.Parse("1995-03-11") },
            new Instructor { FirstMidName = "Fadi", LastName = "Fakhouri", HireDate = DateTime.Parse("2002-07-06") },
            new Instructor { FirstMidName = "Roger", LastName = "Harui", HireDate = DateTime.Parse("1998-07-01") },
            new Instructor { FirstMidName = "Candace", LastName = "Kapoor", HireDate = DateTime.Parse("2001-01-15") },
            new Instructor { FirstMidName = "Roger", LastName = "Zheng", HireDate = DateTime.Parse("2004-02-12") }
        };
        context.Instructors.AddRange(instructors);
        context.SaveChanges();

        var officeAssignments = new OfficeAssignment[]
        {
            new OfficeAssignment { InstructorID = instructors[1].ID, Location = "Smith 17" },
            new OfficeAssignment { InstructorID = instructors[2].ID, Location = "Gowan 27" },
            new OfficeAssignment { InstructorID = instructors[3].ID, Location = "Thompson 304" }
        };
        context.OfficeAssignments.AddRange(officeAssignments);
        context.SaveChanges();

        var english = new Department { Name = "English", Budget = 350000m, StartDate = DateTime.Parse("2007-09-01"), InstructorID = instructors[0].ID };
        var mathematics = new Department { Name = "Mathematics", Budget = 100000m, StartDate = DateTime.Parse("2007-09-01"), InstructorID = instructors[1].ID };
        var engineering = new Department { Name = "Engineering", Budget = 350000m, StartDate = DateTime.Parse("2007-09-01"), InstructorID = instructors[2].ID };
        var economics = new Department { Name = "Economics", Budget = 100000m, StartDate = DateTime.Parse("2007-09-01"), InstructorID = instructors[3].ID };

        var departments = new Department[] { english, mathematics, engineering, economics };
        context.Departments.AddRange(departments);
        context.SaveChanges();

        var courses = new Course[]
        {
            new Course { CourseID = 1050, Title = "Chemistry", Credits = 3, DepartmentID = engineering.DepartmentID },
            new Course { CourseID = 4022, Title = "Microeconomics", Credits = 3, DepartmentID = economics.DepartmentID },
            new Course { CourseID = 4041, Title = "Macroeconomics", Credits = 3, DepartmentID = economics.DepartmentID },
            new Course { CourseID = 1045, Title = "Calculus", Credits = 4, DepartmentID = mathematics.DepartmentID },
            new Course { CourseID = 3141, Title = "Trigonometry", Credits = 4, DepartmentID = mathematics.DepartmentID },
            new Course { CourseID = 2021, Title = "Composition", Credits = 3, DepartmentID = english.DepartmentID },
            new Course { CourseID = 2042, Title = "Literature", Credits = 4, DepartmentID = english.DepartmentID }
        };
        context.Courses.AddRange(courses);
        context.SaveChanges();

        var enrollments = new Enrollment[]
        {
            new Enrollment { StudentID = students[0].ID, CourseID = 1050, Grade = Grade.A },
            new Enrollment { StudentID = students[0].ID, CourseID = 4022, Grade = Grade.C },
            new Enrollment { StudentID = students[0].ID, CourseID = 4041, Grade = Grade.B },
            new Enrollment { StudentID = students[1].ID, CourseID = 1045, Grade = Grade.B },
            new Enrollment { StudentID = students[1].ID, CourseID = 3141, Grade = Grade.F },
            new Enrollment { StudentID = students[1].ID, CourseID = 2021, Grade = Grade.F },
            new Enrollment { StudentID = students[2].ID, CourseID = 1050 },
            new Enrollment { StudentID = students[3].ID, CourseID = 1050 },
            new Enrollment { StudentID = students[3].ID, CourseID = 4022, Grade = Grade.F },
            new Enrollment { StudentID = students[4].ID, CourseID = 4041, Grade = Grade.C },
            new Enrollment { StudentID = students[5].ID, CourseID = 1045 },
            new Enrollment { StudentID = students[6].ID, CourseID = 3141, Grade = Grade.A }
        };
        context.Enrollments.AddRange(enrollments);
        context.SaveChanges();

        courses[0].Instructors = new List<Instructor> { instructors[1], instructors[4] };
        courses[1].Instructors = new List<Instructor> { instructors[3] };
        courses[2].Instructors = new List<Instructor> { instructors[3] };
        courses[3].Instructors = new List<Instructor> { instructors[1] };
        courses[4].Instructors = new List<Instructor> { instructors[1] };
        courses[5].Instructors = new List<Instructor> { instructors[0] };
        courses[6].Instructors = new List<Instructor> { instructors[0] };
        context.SaveChanges();
    }
}
