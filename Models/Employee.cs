using System;

namespace FortuneFinanceApp.Models
{
    public class Employee
    {
        public string EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string Surname { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public double MonthlyBasicSalary { get; set; }

        // Constructor
        public Employee(string id, string fname, string sname, string surname,
                        string gender, DateTime dob, double salary)
        {
            EmployeeID = id;
            FirstName = fname;
            SecondName = sname;
            Surname = surname;
            Gender = gender;
            DateOfBirth = dob;
            MonthlyBasicSalary = salary;
        }

        // Show employee details
        public string show_employee()
        {
            return $"ID: {EmployeeID}\n" +
                   $"Name: {FirstName} {SecondName} {Surname}\n" +
                   $"Gender: {Gender}\n" +
                   $"Date of Birth: {DateOfBirth:dd-MM-yyyy}\n" +
                   $"Monthly Salary: {MonthlyBasicSalary}";
        }
    }
}