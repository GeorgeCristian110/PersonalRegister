using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalRegister
{
    public class Employee
    {
        public string firstName;
        public string lastName;
        public int age;
        public string position;
        public double Salary;
        


        public Employee(string empFirstName, string empLastName, int empAge, string empPosition, double empSalary)
        {
            firstName = empFirstName;
            lastName = empLastName;
            age = empAge;
            position = empPosition;
            Salary = empSalary;
            
        }
    }

}