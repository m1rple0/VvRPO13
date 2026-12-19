using System;

namespace Employees
{
    public class Employee
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime WorksFrom { get; set; }

        public bool IsMan => Gender == "М";

        public DateTime GetPensionDate()
        {
            return IsMan ? BirthDate.AddYears(60) : BirthDate.AddYears(55);
        }

        public int GetAge(DateTime onDate)
        {
            return (int)((onDate - BirthDate).TotalDays / 365);
        }

        public int GetExperience(DateTime onDate)
        {
            return (int)((onDate - WorksFrom).TotalDays / 365);
        }
    }
}