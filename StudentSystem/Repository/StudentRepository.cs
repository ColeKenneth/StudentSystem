using System;
using System.Collections.Generic;
using System.Text;
using StudentSystem.Models;

namespace StudentSystem.Repository
{
    public class StudentRepository
    {
        private readonly Dictionary<int, Student> students = [];

        public void AddStudent(Student student)
        {
            ArgumentNullException.ThrowIfNull(student);

            if (students.ContainsKey(student.StudentId))
            {
                throw new ArgumentException($"Student with ID {student.StudentId} already exists.");
            }

            students.Add(student.StudentId, student);
        }

        public void GroupByYearLevel(YearLevel yearLevel)
        {

            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            var filtered = students.Values
                .Where(s => s.Yearlevel == yearLevel)
                .OrderBy(s => s.LastName)
                .ToList();

            if (filtered.Count == 0)
            {
                Console.WriteLine($"No students found in {yearLevel}");
                return;
            }

            Console.WriteLine($"\n----- {yearLevel} ({filtered.Count} student(s)) -----");
            foreach (var student in filtered)
            {
                Console.WriteLine($"- {student.StudentId}: {student.FirstName} {student.MiddleName} {student.LastName}");
            }
        }

        public bool Exists(int studentID)
        {
            return students.ContainsKey(studentID);
        }

        public Student GetStudentById(int studentID)
        {
            if (!students.TryGetValue(studentID, out Student? student))
            {
                throw new KeyNotFoundException($"Student not found with ID of {studentID}.");
            }

            return student;
        }

        public List<Student> GetAllStudents() => [.. students.Values];

        public void UpdateStudent(Student student)
        {
            if (!students.ContainsKey(student.StudentId))
            {
                throw new KeyNotFoundException("Student not found.");
            }
            students[student.StudentId] = student;
        }

        public List<Student> FindByLastName(string lastName)
        {
            return [.. students.Values.Where(s => s.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase))];
        }

        public bool DeleteIfStudentExists(int studentID)
        {
            if (!students.ContainsKey(studentID))
            {
                throw new KeyNotFoundException($"Student not found with an ID of {studentID}");
            }

            return students.Remove(studentID);
        }

        public int TotalCount() => students.Count;
    }
}