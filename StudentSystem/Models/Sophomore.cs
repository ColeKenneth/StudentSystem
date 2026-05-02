using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    public class Sophomore : Student 
    {
        private string _declaredMajor = string.Empty;
        private int _generalEducationCredits;

       public Sophomore(int studentID, string firstName, string? middleName, string lastName, int age, YearLevel yearLevel,
           string declaredMajor, int generalEducationCredits, bool eligibleForMinor) : 
            base(studentID, firstName, middleName, lastName, age, yearLevel)
        {
            DeclaredMajor = declaredMajor;
            GeneralEducationCredits = generalEducationCredits;
            IsEligibleForMinor = eligibleForMinor;

        }

        public string DeclaredMajor
        {
            get => _declaredMajor;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("This field is required: ", nameof(DeclaredMajor));
                }
                _declaredMajor = value;
            }
        }

        public int GeneralEducationCredits
        {
            get => _generalEducationCredits;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Credits cannot be zero or negative.");
                }
                _generalEducationCredits = value;
            }
        }

        public bool IsEligibleForMinor { get; set; }
        public override string ToString()
        {
            return base.ToString() + $"""

                Declared Major: {DeclaredMajor}
                General Education Credits: {GeneralEducationCredits}
                Is Eligible for Minor? {(IsEligibleForMinor ? "Yes" : "No")}
                """;
        }
    }
}
