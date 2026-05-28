using System;
using System.Collections.Generic;

// null safety
string regionLegacy = null!;

try
{
    Console.WriteLine(regionLegacy.ToUpper());
}
catch (NullReferenceException ex)
{
    Console.WriteLine($"Legacy crash caught: {ex.Message}");
}

Console.WriteLine("\n=============");
Console.WriteLine("Exercise 1 - null Safety");
Console.WriteLine("=================");

// Nullable bariable
string? region = null;

// Null conditional operator
string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

// Null coalescing operator
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

// Null coalescing assignment
region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");

// TMS Variables
Console.WriteLine("\n==============");
Console.WriteLine("TMS Variables");
Console.WriteLine("==============");

string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m;
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");


// exercise 2 primitive types and Financial Precision
 Console.WriteLine("\n=============");
 Console.WriteLine("Exercise 2 - Primitive Types ");
Console.WriteLine("=================");

// Legacy double implementation
double grantPerStudentDouble = 1999.99;
double totalAllocationDouble = grantPerStudentDouble * 100_000;

Console.WriteLine($"Total allocated (double): {totalAllocationDouble:R}");

//Fixed decimal implementation
decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000m;

Console.WriteLine($"Total allocated (decimal): {totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");

// Exercise 3 Records and Encapsulatoin
Console.WriteLine("\n=============");
Console.WriteLine("Exercisev 3 - Enrollment Record");
Console.WriteLine("=================");

var enrollment = new EnrollmentRecord(
    "STU-001",
    "CS-401",
    DateTime.UtcNow
);

Console.WriteLine(enrollment);
//upcoming this line to test compiler protection
// enrollment.CourseCode = "HACKED";

var corrected = enrollment with
{
    CourseCode = "CS-402"
};
Console.WriteLine(corrected);

var duplicate = new EnrollmentRecord(
    "STU-001",
    "CS-401",
    enrollment.EnrolledAt
);
Console.WriteLine($"Same data? {enrollment == duplicate}");

// Course validation
Console.WriteLine("\n===============");
Console.WriteLine("Exercise 3 part 2- course");
Console.WriteLine("=================");

var course = new Course
{
    Code = "CS-401",
    Title = "Advanced C#",
    Capacity = 30
};
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");
try
{
    course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

try
{
    course.Title = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

// part 3 - Student Model
Console.WriteLine("\n=============");
Console.WriteLine("Exercise 3 part 3 - Student");
Console.WriteLine("=================");

var s = new Student
{
    Id = "S1",
    Name = "Abeba",
    Age = 20,
    GPA = 3.8m
};
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");

// Excerise 3B - Interface Contracts
Console.WriteLine("\n=============");
Console.WriteLine("Exercise 3 part B - Interface Contracts");
Console.WriteLine("=================");

void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Grade Repot --");
    foreach (var item in assessments)
    {
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
    }
}

IGradable[] cohortAssessments =
 [
  new Quiz
  {
     Title = "C# Basics",
     CorrectAnswers = 18,
     TotalQuestions = 20 
  } ,
  new LabAssignment
  {
      Title = "Registration API",
      FunctionalityScore = 90m,
      CodeQualityScore = 85m
  }
];

PrintGradeReport(cohortAssessments);

Console.WriteLine("\n==============");
Console.WriteLine("Session 1 complete");
Console.WriteLine("=================");
