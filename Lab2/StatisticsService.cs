using System;
using System.Collections.Generic;

namespace Employees
{
    public class StatisticsResult
    {
        public int Total { get; set; }
        public int Men { get; set; }
        public int Women { get; set; }
        public int Pensioners { get; set; }
        public int MenPensioners { get; set; }
        public int WomenPensioners { get; set; }
        public double MidAge { get; set; }
        public double AvgToPension { get; set; }
    }

    public class StatisticsService
    {
        public StatisticsResult Calculate(List<Employee> employees, DateTime onDate)
        {
            var result = new StatisticsResult();
            result.Total = employees.Count;

            foreach (var emp in employees)
            {
                if (emp.IsMan) result.Men++; else result.Women++;

                DateTime pensionDate = emp.GetPensionDate();
                if (pensionDate < onDate)
                {
                    result.Pensioners++;
                    if (emp.IsMan) result.MenPensioners++; else result.WomenPensioners++;
                }

                result.MidAge += emp.GetAge(onDate);
                result.AvgToPension += (pensionDate - onDate).TotalDays / 365;
            }

            if (result.Total > 0)
            {
                result.MidAge /= result.Total;
                result.AvgToPension /= result.Total;
            }

            return result;
        }
    }
}