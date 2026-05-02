using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    public class Junior : Student
    {
        private int _internshipHours;
        private string _specialization = string.Empty;
        private List<string> _technicalElectives = new List<string>();

        public Junior (int studentID, string firstName, string? middleName, string lastName, int age, YearLevel yearLevel,
            int internshipHours, string specialization, List<String> technicalElectives) : 
            base(studentID, firstName, middleName, lastName, age, yearLevel)
        {
            InternshipHours = internshipHours;
            Specialization = specialization;
            TechnicalElectives = technicalElectives ?? new List<string>();
        }

        public int InternshipHours
        {
            get => _internshipHours;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Internship hours cannot be zero and below.");
                }

                _internshipHours = value;
            }
        }

        public string Specialization
        {
            get => _specialization;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("This field is required: ", nameof(Specialization));
                }
                _specialization = value;
            }
        }

        public List<string> TechnicalElectives
        {
            get => _technicalElectives;
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("Electives cannot be null.");
                }

                _technicalElectives = new List<string>(value);
            }
        }

        public override string ToString()
        {
            string electives = TechnicalElectives.Count > 0 ? string.Join(", ", TechnicalElectives) : "None";
            return base.ToString() + $"""

                Internship Hours: {InternshipHours}
                Specialization: {Specialization}
                Technical Electives: {electives}
                """;
        }
    }
}