using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    public class Senior : Student
    {
        private string _thesisTitle = string.Empty;
        private DateOnly _expectedGraduationDate;

        public Senior(int studentID, string firstName, string? middleName, string lastName, int age, YearLevel yearLevel,
            string thesisTitle, DateOnly expectedGraduationDate, bool careerReady) : 
            base (studentID, firstName, middleName, lastName, age, yearLevel)
        {
            ThesisTitle = thesisTitle;
            ExpectedGraduationDate = expectedGraduationDate;
            IsCareerReady = careerReady;

        }

        public string ThesisTitle
        {
            get => _thesisTitle;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Thesis title is required: ", nameof(ThesisTitle));
                }

                _thesisTitle = value;
            }
        }

        public DateOnly ExpectedGraduationDate
        {
            get => _expectedGraduationDate;
            set
            {
                if (value <= DateOnly.FromDateTime(DateTime.Now))
                {
                    throw new ArgumentException("Graduation cannot happen in the past.");
                }

                DateOnly graduationPeriod = DateOnly.FromDateTime(DateTime.Now).AddYears(2);

                if (value > graduationPeriod)
                {
                    throw new ArgumentException("Graduation date is out of range.");
                }

                _expectedGraduationDate = value;
            }
        }

        public bool IsCareerReady { get; set; }

        public override string ToString()
        {
            return base.ToString() + $"""

                Thesis Title: {ThesisTitle}
                Expected Graduation Date: {ExpectedGraduationDate}
                Is Career Ready? {(IsCareerReady ? "Yes" : "No")}
                """;
        }
    }
}