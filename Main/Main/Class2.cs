using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    public abstract class Employee : IEmployee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }
        public string JobTitle { get; set; }

        public Employee(string firstName, string lastName, string department, string jobTitle)
        {
            FirstName = firstName;
            LastName = lastName;
            Department = department;
            JobTitle = jobTitle;
        }
        public abstract decimal CalculateSalary();
        public void DisplaySalary()
        {
            Console.WriteLine($"=====Employee Management System=====\nName: {FirstName} {LastName}\nDepartment: {Department}\nJob Title: {JobTitle}\nCalculated Salary: {CalculateSalary().ToString("C2")}\n-------------------------------------");
        }
    }

    public class FullTimeEmployee : Employee
    {
        decimal MonthlySalary { get; set; }
        public FullTimeEmployee(string firstName, string lastName, string department, string jobTitle, decimal monthlySalary)
            : base(firstName, lastName, department, jobTitle)
        {
            MonthlySalary = monthlySalary;
        }
        public override decimal CalculateSalary()
        {
            return MonthlySalary*12;
        }
    }

    public class PartTimeEmployee : Employee
    {
        decimal RatePerHour { get; set; }
        int TotalHoursWorked { get; set; }
        public PartTimeEmployee(string firstName, string lastName, string department, string jobTitle, decimal hourlyRate, int hoursWorked)
            : base(firstName, lastName, department, jobTitle)
        {
            RatePerHour = hourlyRate;
            TotalHoursWorked = hoursWorked;
        }
        public void AddHours(int hours)
        {
            TotalHoursWorked += hours;
        }
        public override decimal CalculateSalary()
        {
            return RatePerHour * TotalHoursWorked;
        }
    }

    public class ContractEmployee : Employee
    {
        decimal RatePerHour { get; set; }
        int TotalHoursWorked { get; set; }
        public ContractEmployee(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour, int totalHoursWorked)
            : base(firstName, lastName, department, jobTitle)
        {
            RatePerHour = ratePerHour;
            TotalHoursWorked = totalHoursWorked;
        }
        public void AddHours(int hours)
        {
            TotalHoursWorked += hours;
        }
        public override decimal CalculateSalary()
        {
            return RatePerHour * TotalHoursWorked;
        }
    }

    public class Intern : Employee
    {
        decimal MonthlyStipend { get; set; }
        public Intern(string firstName, string lastName, string department, string jobTitle, decimal monthlyStipend)
            : base(firstName, lastName, department, jobTitle)
        {
            MonthlyStipend = monthlyStipend;
        }
        public override decimal CalculateSalary()
        {
            return MonthlyStipend;
        }
    }
}
