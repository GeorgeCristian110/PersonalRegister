using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalRegister
{
    public class Registry
    {
        public List<Employee> employess = new List<Employee>();


        public void AddEmployee(string firstName, string lastName, 
           int age, string position, double Salary)
        {
        Employee newEmp = new Employee(firstName, lastName, age, position, Salary);


            employess.Add(newEmp);
        }

        public void PrintEmployeeInformation ()
        {
            if (employess.Count == 0)
            {
                Console.WriteLine("\nThe registry is empty");
                return;
            }
            
            Console.WriteLine("\n--- Current Employees ---");
            foreach (Employee emp in employess) 
            {
                Console.WriteLine($"Name: {emp.firstName} {emp.lastName} " +
                    $"| Position: {emp.position} | Salary: {emp.Salary}");
            }

            Console.WriteLine("-----------------------------------");
        }

    }

}
