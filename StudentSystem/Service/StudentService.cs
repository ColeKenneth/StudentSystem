using StudentSystem.Models;
using StudentSystem.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace StudentSystem.Service
{
    public class StudentService
    {
        private readonly StudentRepository repository = new();

        public void Run()
        {
            string choice;
            do
            {
                ShowMenu();
                choice = Console.ReadLine()?.Trim().ToUpper() ?? string.Empty;

                try 
                {
                    switch (choice)
                    {
                        case "A": AddStudent(); break;
                        case "B": GroupByYearLevel(); break;
                        case "C": CheckIfStudentExists(); break;
                        case "D": GetStudentByStudentId(); break;
                        case "E": GetAllStudents(); break;
                        case "F": UpdateMenu(); break;
                        case "G": FindStudentByLastName(); break;
                        case "H": DeleteStudent(); break;
                        case "I": TotalNumberOfStudents(); break;
                        case "X": Console.WriteLine("Exiting..."); break;
                        default: Console.WriteLine("Invalid choice."); break;

                    }

                } catch (ArgumentException e)
                {
                    Console.WriteLine($"ERROR: {e.Message}");
                } catch (Exception e)
                {
                    Console.WriteLine($"SYSTEM ERROR: {e.Message}");
                }

            } while (!choice.Equals("X"));
        }

        private static void ShowMenu()
        {
            Console.WriteLine($"""
                ======== STUDENT MANAGEMENT SYSTEM ========
                A. Add Student
                B. Group by Year Level
                C. Check If Student Exists
                D. Get Student by ID
                E. Get All Students
                F. Update Student
                G. Find Student by Last Name
                H. Delete Student
                I. Get Total Number of Students
                X. Exit
                """);
            Console.Write("Enter choice: ");
        }

        private static int GetNumber(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string inputValue = Console.ReadLine()?.Trim() ?? string.Empty;
                    return int.Parse(inputValue);
                } catch (FormatException)
                {
                    Console.WriteLine("Please enter a number.");
                }
            }
        }

        private static YearLevel GetYearLevel()
        {
            while (true)
            {
                Console.WriteLine($"""
                    Year Level:
                    1. Freshman
                    2. Sophomore
                    3. Junior
                    4. Senior
                    """);
                Console.Write("Enter Year Level: ");

                if (int.TryParse(Console.ReadLine()?.Trim(), out int yearLevel))
                {
                    switch (yearLevel)
                    {
                        case 1: return YearLevel.Freshman;
                        case 2: return YearLevel.Sophomore;
                        case 3: return YearLevel.Junior;
                        case 4: return YearLevel.Senior;
                        default: Console.WriteLine("Invalid year level."); break;
                    }
                } else
                {
                    Console.WriteLine("Invalid input. Please select from 1-4.");
                }
            }
        }

        private void AddStudent()
        {
            int studentID = GetNumber("Student ID: ");

            Console.Write("First Name: ");
            string firstName = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Middle Name: ");
            string? input = Console.ReadLine()?.Trim();
            string? middleName = string.IsNullOrWhiteSpace(input) ? null : input;

            Console.Write("Last Name: ");
            string lastName = Console.ReadLine()?.Trim() ?? string.Empty;

            int age = GetNumber("Age: ");

            YearLevel yearLevel = GetYearLevel();

            switch (yearLevel)
            {
                case YearLevel.Freshman:
                    bool isOrientationComplete = false;
                    while (true)
                    {
                        Console.Write("Is Orientation Complete? (true/false): ");
                        if (bool.TryParse(Console.ReadLine()?.Trim() ?? string.Empty, out isOrientationComplete)) break;

                        Console.WriteLine("Invalid input provided. Please use true or false.");
                    }

                    Console.Write("High School Origin: ");
                    string highSchoolOrigin = Console.ReadLine()?.Trim() ?? string.Empty;

                    double entranceExamScore = 0.0;
                    while (true)
                    {
                        Console.Write("Entrance Exam Score: ");
                        if (double.TryParse(Console.ReadLine()?.Trim(), out entranceExamScore)) break;
                        Console.WriteLine("Invalid score. Please try again.");
                    }

                    Freshman freshman = new(studentID, firstName, middleName, lastName, age, YearLevel.Freshman, isOrientationComplete, highSchoolOrigin, entranceExamScore);
                    repository.AddStudent(freshman);
                    Console.WriteLine("Freshman added successfully.");
                    break;
                case YearLevel.Sophomore:
                    Console.Write("Declared Major: ");
                    string declaredMajor = Console.ReadLine()?.Trim() ?? string.Empty;

                    int generalEducationCredits = GetNumber("General Education Credits: ");

                    bool eligibleForMinor = false;
                    while (true)
                    {
                        Console.Write("Is Eligible for Minor? (true/false): ");
                        if (bool.TryParse(Console.ReadLine()?.Trim(), out eligibleForMinor)) break;
                        Console.WriteLine("Invalid input provided. Please type true or false.");
                    }

                    Sophomore sophomore = new(studentID, firstName, middleName, lastName, age, YearLevel.Sophomore, declaredMajor, generalEducationCredits, eligibleForMinor);
                    repository.AddStudent(sophomore);
                    Console.WriteLine("Sophomore added successfully.");
                    break;
                case YearLevel.Junior:
                    List<string> electives = [];
                    int internshipHours = GetNumber("Internship Hours: ");

                    Console.Write("Specialization: ");
                    string specialization = Console.ReadLine()?.Trim() ?? string.Empty;

                    Console.WriteLine("Enter your electives (type 'done' to finish): ");
                    while (true)
                    {
                        Console.Write("- ");
                        string elective = Console.ReadLine()?.Trim() ?? string.Empty;

                        if (elective.Equals("done", StringComparison.OrdinalIgnoreCase)) break;
                        if (!string.IsNullOrWhiteSpace(elective)) electives.Add(elective);
                    }
                    Junior junior = new(studentID, firstName, middleName, lastName, age, YearLevel.Junior, internshipHours, specialization, electives);
                    repository.AddStudent(junior);
                    Console.WriteLine("Junior added successfully.");
                    break;
                case YearLevel.Senior:
                    Console.Write("Thesis Title: ");
                    string thesisTitle = Console.ReadLine()?.Trim() ?? string.Empty;

                    DateOnly expectedGraduation;
                    while (true)
                    {
                        Console.Write("Expected Graduation Date (YYYY-MM-DD):");
                        string inputDate = Console.ReadLine()?.Trim() ?? string.Empty;

                        if (DateOnly.TryParse(inputDate, out expectedGraduation)) break;
                        Console.WriteLine("Invalid date format. Use YYYY-MM-DD.");
                    }

                    bool isCareerReady = false;
                    while (true)
                    {
                        Console.Write("Is Career Ready? (true/false): ");
                        if (bool.TryParse(Console.ReadLine()?.Trim(), out isCareerReady)) break;
                        Console.WriteLine("Invalid input. Please type true or false.");
                    }
                    Senior senior = new(studentID, firstName, middleName, lastName, age, YearLevel.Senior, thesisTitle, expectedGraduation, isCareerReady);
                    repository.AddStudent(senior);
                    Console.WriteLine("Senior added to repository.");
                    break;
                default: Console.WriteLine("Invalid year level."); break;
            }
        }

        private void GroupByYearLevel()
        {
            YearLevel yearLevel = GetYearLevel();
            repository.GroupByYearLevel(yearLevel);
        }

        private void CheckIfStudentExists()
        {
            int studentID = GetNumber("Enter student ID: ");
            if (repository.Exists(studentID))
            {
                Console.WriteLine($"Student with student ID of {studentID} exists.");
            } 
            else
            {
                Console.WriteLine($"Student with a student ID of {studentID} does not exist.");
            }
        }

        private void GetStudentByStudentId()
        {
            int studentID = GetNumber("Enter student ID: ");
            
            try
            {
                Student student = repository.GetStudentById(studentID);
                Console.WriteLine(student);
            } catch (KeyNotFoundException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private void GetAllStudents()
        {
            List<Student> students = repository.GetAllStudents();

            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
            }
            else
            {
                foreach (var student in students)
                {
                    Console.WriteLine(student);
                }
                Console.WriteLine($"Total number of students: {students.Count}");
            }
        }

        private void UpdateMenu()
        {
            Console.WriteLine($"""
                UPDATE MENU
                1. Update Student Base
                2. Update Freshmen
                3. Update Sophomore
                4. Update Junior
                5. Update Electives
                6. Update Senior
                """);
            int choice = GetNumber("Enter choice: ");
            int studentID = GetNumber("Enter student ID to update: ");

            if (!repository.Exists(studentID))
            {
                Console.WriteLine("Student not found.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("First Name: ");
                    string firstName = Console.ReadLine()?.Trim() ?? string.Empty;

                    Console.Write("Middle Name: ");
                    string? inputtedName = Console.ReadLine()?.Trim();
                    string? middleName = string.IsNullOrWhiteSpace(inputtedName) ? null : inputtedName;

                    Console.Write("Last Name: ");
                    string lastName = Console.ReadLine()?.Trim() ?? string.Empty;

                    int age = GetNumber("Age: ");

                    var existingStudent = repository.GetStudentById(studentID);

                    switch (existingStudent.Yearlevel)
                    {
                        case YearLevel.Freshman:
                            var freshman = (Freshman)existingStudent;
                            var updatedFreshman = new Freshman(freshman.StudentId, firstName, middleName, lastName, age,
                                freshman.Yearlevel, freshman.IsOrientationComplete, freshman.HighSchoolOrigin, freshman.EntranceExamScore);
                            repository.UpdateStudent(updatedFreshman);
                            Console.WriteLine("Freshman student base successfully updated.");
                            break;
                        case YearLevel.Sophomore:
                            var sophomore = (Sophomore)existingStudent;
                            var updatedSophomore = new Sophomore(sophomore.StudentId, firstName, middleName, lastName, age,
                                sophomore.Yearlevel, sophomore.DeclaredMajor, sophomore.GeneralEducationCredits, sophomore.IsEligibleForMinor);
                            repository.UpdateStudent(updatedSophomore);
                            Console.WriteLine("Sophomore student base successfully updated.");
                            break;
                        case YearLevel.Junior:
                            var junior = (Junior)existingStudent;
                            var updatedJunior = new Junior(junior.StudentId, firstName, middleName, lastName, age,
                                junior.Yearlevel, junior.InternshipHours, junior.Specialization, junior.TechnicalElectives);
                            repository.UpdateStudent(updatedJunior);
                            Console.WriteLine("Junior student base successfully updated.");
                            break;
                        case YearLevel.Senior:
                            var senior = (Senior)existingStudent;
                            var updatedSenior = new Senior(senior.StudentId, firstName, middleName, lastName, age,
                                senior.Yearlevel, senior.ThesisTitle, senior.ExpectedGraduationDate, senior.IsCareerReady);
                            repository.UpdateStudent(updatedSenior);
                            Console.WriteLine("Senior student base successfully updated.");
                            break;
                    }
                    break;
                case 2:
                    bool isOrientationComplete = false;
                    while (true)
                    {
                        Console.Write("Is Orientation Complete? (true/false): ");
                        if (bool.TryParse(Console.ReadLine()?.Trim() ?? string.Empty, out isOrientationComplete)) break;
                        Console.WriteLine("Invalid input. Please type true or false.");
                    }

                    Console.Write("High School Origin: ");
                    string highSchoolOrigin = Console.ReadLine()?.Trim() ?? string.Empty;

                    double entranceExamScore = 0.0;
                    while (true)
                    {
                        Console.Write("Entrance Exam Score: ");
                        if (double.TryParse(Console.ReadLine()?.Trim(), out entranceExamScore)) break;
                        Console.WriteLine("Invalid score. Please enter a number.");
                    }

                    var existingFreshman = repository.GetStudentById(studentID);
                    if (existingFreshman.Yearlevel != YearLevel.Freshman)
                    {
                        Console.WriteLine("Student is not a freshman. Cannot update freshman student.");
                        return;
                    }
                    var freshmanStudent = (Freshman)existingFreshman;
                    var updatedFreshmanStudent = new Freshman(freshmanStudent.StudentId, freshmanStudent.FirstName,
                        freshmanStudent.MiddleName, freshmanStudent.LastName, freshmanStudent.Age, freshmanStudent.Yearlevel,
                        isOrientationComplete, highSchoolOrigin, entranceExamScore);
                    repository.UpdateStudent(updatedFreshmanStudent);
                    Console.WriteLine("Freshman student updated successfully.");
                    break;
                case 3:
                    Console.Write("Declared Major: ");
                    string declaredMajor = Console.ReadLine()?.Trim() ?? string.Empty;

                    int generalEducationCredits = GetNumber("General Education Credits: ");

                    bool isEligibleForMinor = false;
                    while (true)
                    {
                        Console.Write("Is Eligible for Minor? (true/false): ");
                        if (bool.TryParse(Console.ReadLine()?.Trim(), out isEligibleForMinor)) break;
                        Console.WriteLine("Invalid input provided. Please type true or false.");
                    }

                    var existingSophomore = repository.GetStudentById(studentID);
                    if (existingSophomore.Yearlevel != YearLevel.Sophomore)
                    {
                        Console.WriteLine("Student is not a sophomore. Cannot update sophomore student.");
                        return;
                    }
                    var sophomoreStudent = (Sophomore)existingSophomore;
                    var updatedSophomoreStudent = new Sophomore(sophomoreStudent.StudentId, sophomoreStudent.FirstName,
                        sophomoreStudent.MiddleName, sophomoreStudent.LastName, sophomoreStudent.Age, sophomoreStudent.Yearlevel,
                        declaredMajor, generalEducationCredits, isEligibleForMinor);
                    repository.UpdateStudent(updatedSophomoreStudent);
                    Console.WriteLine("Sophomore student updated successfully.");
                    break;
                case 4:
                    int internshipHours = GetNumber("Internship Hours: ");

                    Console.Write("Specialization: ");
                    string specialization = Console.ReadLine()?.Trim() ?? string.Empty;

                    var existingJunior = repository.GetStudentById(studentID);
                    if (existingJunior.Yearlevel != YearLevel.Junior)
                    {
                        Console.WriteLine("Student is not a junior. Cannot update junior student.");
                        return;
                    }
                    var juniorStudent = (Junior)existingJunior;
                    var updatedJuniorStudent = new Junior(juniorStudent.StudentId, juniorStudent.FirstName,
                        juniorStudent.MiddleName, juniorStudent.LastName, juniorStudent.Age, juniorStudent.Yearlevel,
                        internshipHours, specialization, juniorStudent.TechnicalElectives);
                    repository.UpdateStudent(updatedJuniorStudent);
                    Console.WriteLine("Junior student updated successfully.");
                    break;
                case 5:
                    List<string> updatedElectives = [];
                    string input;

                    Console.WriteLine("Enter your updated electives (type 'done' to finish): ");
                    while (true)
                    {
                        Console.Write("- ");
                        input = Console.ReadLine()?.Trim() ?? string.Empty;

                        if (input.Equals("done", StringComparison.OrdinalIgnoreCase)) break;
                        if (!string.IsNullOrWhiteSpace(input)) updatedElectives.Add(input);
                    }
                    var existingJuniorWithElectives = repository.GetStudentById(studentID);
                    if (existingJuniorWithElectives.Yearlevel != YearLevel.Junior)
                    {
                        Console.WriteLine("Student is not a junior. Cannot update electives.");
                        return;
                    }

                    var juniorForElectives = (Junior)existingJuniorWithElectives;
                    var updatedJuniorWithElectives = new Junior(juniorForElectives.StudentId, juniorForElectives.FirstName,
                        juniorForElectives.MiddleName, juniorForElectives.LastName, juniorForElectives.Age, juniorForElectives.Yearlevel,
                        juniorForElectives.InternshipHours, juniorForElectives.Specialization, updatedElectives);
                    repository.UpdateStudent(updatedJuniorWithElectives);
                    Console.WriteLine("Electives updated successfully.");
                    break;
                case 6:
                    Console.Write("Thesis Title: ");
                    string thesisTitle = Console.ReadLine()?.Trim() ?? string.Empty;

                    DateOnly expectedGraduation;
                    while (true)
                    {
                        Console.Write("Expected Graduation Date (YYYY-MM-DD):");
                        string inputDate = Console.ReadLine()?.Trim() ?? string.Empty;
                        if (DateOnly.TryParse(inputDate, out expectedGraduation)) break;
                        Console.WriteLine("Invalid date format. Use YYYY-MM-DD.");
                    }

                    bool isCareerReady = false;
                    while (true)
                    {
                        Console.Write("Is Career Ready? (true/false): ");
                        if (bool.TryParse(Console.ReadLine()?.Trim(), out isCareerReady)) break;
                        Console.WriteLine("Invalid input provided. Please type true or false.");
                    }

                    var seniorStudent = repository.GetStudentById(studentID);
                    if (seniorStudent.Yearlevel != YearLevel.Senior)
                    {
                        Console.WriteLine("Student is not a senior. Cannot update senior student.");
                        return;
                    }

                    var existingSenior = (Senior)seniorStudent;
                    var updatedSeniorStudent = new Senior(seniorStudent.StudentId, seniorStudent.FirstName,
                        seniorStudent.MiddleName, seniorStudent.LastName, seniorStudent.Age, seniorStudent.Yearlevel,
                        thesisTitle, expectedGraduation, isCareerReady);
                    repository.UpdateStudent(updatedSeniorStudent);
                    Console.WriteLine("Senior student updated successfully.");
                    break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }

        private void FindStudentByLastName()
        {
            Console.Write("Enter last name: ");
            string lastName = Console.ReadLine()?.Trim() ?? string.Empty;

            List<Student> students = repository.FindByLastName(lastName);

            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine($"Students with last name {lastName}: {students.Count}");
            foreach (var student in students)
            {
                Console.WriteLine($"Student ID: {student.StudentId} - {student.FirstName} {student.LastName}");
            }

        }

        private void DeleteStudent()
        {
            int studentID = GetNumber("Enter student ID: ");

            if (!repository.Exists(studentID))
            {
                Console.WriteLine("Student not found.");
                return;
            }

            repository.DeleteIfStudentExists(studentID);
            Console.WriteLine($"Student with ID of {studentID} successfully removed.");
        }

        private void TotalNumberOfStudents() => Console.WriteLine($"Total number of students: {repository.TotalCount()}");
    }
}
