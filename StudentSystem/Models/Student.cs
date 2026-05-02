using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    public class Student
    {
        private string _firstName = string.Empty;
        private string? _middleName = null;
        private string _lastname = string.Empty;
        private int _age;

        public Student(int studentID, string firstName, string? middleName, string lastName, int age, YearLevel yearLevel) 
        {
            StudentId = studentID;
            FirstName = firstName;
            MiddleName = middleName;
            LastName = lastName;
            Age = age;
            Yearlevel = yearLevel;
        }

        
        public int StudentId { get; init; }

        public string FirstName
        {
            get => _firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be empty or whitespace.");
                    
                }
                _firstName = value;
            }
        }

        public string? MiddleName
        {
            get => _middleName;
            set => _middleName = string.IsNullOrEmpty(value) ? null : value;
        }

        public string LastName
        {
            get => _lastname;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Last name cannot be empty or whitespace.");
                }
                _lastname = value;
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (value < 1 || value > 40)
                {
                    throw new ArgumentException("Age range is from 1 to 40.");
                }
                _age = value;
            }
        }

        public YearLevel Yearlevel { get; init; }

        public override bool Equals(object? obj)
        {
            return obj is Student student &&
                   StudentId == student.StudentId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(StudentId);
        }

        public override string ToString()
        {
            return $"""
                STUDENT DETAILS:
                Student ID: {StudentId}
                First Name: {FirstName}
                Middle Name: {MiddleName ?? "N/A"}
                Last Name: {LastName}
                Age: {Age}
                Year Level: {Yearlevel}
                """;
        }

        
    }
}
