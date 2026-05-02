using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    public class Freshman : Student
    {
        private string _highSchoolOrigin = string.Empty;
        private double _entranceExamScore;

        public Freshman(int studentID, string firstName, string? middleName, string lastName, int age, YearLevel yearLevel, 
            bool orientationComplete, string highSchoolOrigin, double entranceExamScore) : 
            base(studentID, firstName, middleName, lastName, age, yearLevel)
        { 
            IsOrientationComplete = orientationComplete;
            HighSchoolOrigin = highSchoolOrigin;
            EntranceExamScore = entranceExamScore;


        }

        public bool IsOrientationComplete { get; set; }

        public string HighSchoolOrigin
        {
            get => _highSchoolOrigin;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("This field is required: ", nameof(HighSchoolOrigin));
                }

                _highSchoolOrigin = value;
            }
            
            
        }

        public double EntranceExamScore
        {
            get => _entranceExamScore;
            set
            {
                if (value < 75 || value > 100)
                {
                    throw new ArgumentException("Student failed to pass the 75 mark threshold.");
                }
                _entranceExamScore = value;
            }
        }

        public override string ToString()
        {
            return base.ToString() + $"""

                Is Orientation Complete? {(IsOrientationComplete ? "Completed" : "Pending")}
                High School Origin: {HighSchoolOrigin}
                Entrance Exam Score: {EntranceExamScore:F2}%
                """;
        }
    }
}
