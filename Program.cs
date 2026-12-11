/******************************************************************************
 * Author: Christopher Creamer
 * Date: December 10, 2026
 * Course: SDC320L Advanced Object-Oriented Programming Using C# LAB
 * Purpose: Main entry point for Project Week 4 demonstrating SQLite CRUD
 *          operations alongside abstraction, constructors, and access specifiers.
 ******************************************************************************/

using System;
using System.Collections.Generic;

namespace EmployeeManagementApp
{
    class Program
    {
        static void Main(string[] args)
        {
            ConsoleHelper.ShowWeek4Banner("SQLite Database CRUD Operations", "Christopher Creamer");

            var repo = new EmployeeRepository("employees.db");

            if (repo.GetEmployees().Count == 0)
            {
                var devDept = new JobDetails("Software Engineering", "Building A, Suite 200");
                var hrDept = new JobDetails("Human Resources", "Building B, Suite 105");

                // [INLINE DOC: Constructors & Abstraction] Instantiating derived classes via constructors
                var emp1 = new SalariedEmployee(101, "Sarah Jenkins", devDept, 85000.00m, "ENG-101");
                var emp2 = new HourlyEmployee(102, "Marcus Vance", hrDept, 24.50m, 40.0, "HRL-102");

                repo.CreateEmployee(emp1, emp1.AnnualSalary, 40.0);
                repo.CreateEmployee(emp2, emp2.HourlyRate, emp2.HoursWorked);
            }

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- Employee SQLite CRUD Menu ---");
                Console.WriteLine("1. Read / Display All Employees");
                Console.WriteLine("2. Read / Search Employees by Name or Department");
                Console.WriteLine("3. Create New Employee");
                Console.WriteLine("4. Update Existing Employee");
                Console.WriteLine("5. Delete Employee");
                Console.WriteLine("Q. Quit Application");
                Console.Write("Select an option: ");

                string input = Console.ReadLine()?.Trim() ?? string.Empty;
                Console.WriteLine();

                if (input == "1")
                {
                    DisplayEmployeeList(repo.GetEmployees());
                }
                else if (input == "2")
                {
                    Console.Write("Enter name or department keyword to search: ");
                    string? term = Console.ReadLine();
                    DisplayEmployeeList(repo.GetEmployees(term));
                }
                else if (input == "3")
                {
                    int id = ConsoleHelper.ReadInt("Enter new Employee ID: ");
                    string name = ConsoleHelper.ReadRequired("Enter Full Name: ");
                    string dept = ConsoleHelper.ReadRequired("Enter Department Name: ");
                    string loc = ConsoleHelper.ReadRequired("Enter Office Location: ");
                    string type = ConsoleHelper.ReadRequired("Enter Type (Salaried or Hourly): ");
                    decimal comp = ConsoleHelper.ReadDecimal(
                        type.Equals("Hourly", StringComparison.OrdinalIgnoreCase)
                            ? "Enter Hourly Rate: "
                            : "Enter Annual Salary: ");

                    var job = new JobDetails(dept, loc);

                    // [INLINE DOC: Abstraction] Instantiating concrete subtype for database persistence
                    Employee newEmp = type.Equals("Hourly", StringComparison.OrdinalIgnoreCase)
                        ? new HourlyEmployee(id, name, job, comp)
                        : new SalariedEmployee(id, name, job, comp);

                    double hours = newEmp is HourlyEmployee h ? h.HoursWorked : 40.0;
                    if (repo.CreateEmployee(newEmp, comp, hours))
                    {
                        Console.WriteLine("Employee saved to SQLite database.");
                    }
                }
                else if (input == "4")
                {
                    int id = ConsoleHelper.ReadInt("Enter Employee ID to update: ");
                    string newName = ConsoleHelper.ReadRequired("Enter updated Full Name: ");
                    string newDept = ConsoleHelper.ReadRequired("Enter updated Department Name: ");
                    string newLoc = ConsoleHelper.ReadRequired("Enter updated Office Location: ");
                    decimal newComp = ConsoleHelper.ReadDecimal("Enter updated Annual Salary or Hourly Rate: ");

                    Console.WriteLine(repo.UpdateEmployee(id, newName, newDept, newLoc, newComp)
                        ? "Employee record updated in SQLite."
                        : "No employee found with that ID.");
                }
                else if (input == "5")
                {
                    int id = ConsoleHelper.ReadInt("Enter Employee ID to delete: ");
                    Console.WriteLine(repo.DeleteEmployee(id)
                        ? "Employee record deleted from SQLite."
                        : "No employee found with that ID.");
                }
                else if (input.Equals("Q", StringComparison.OrdinalIgnoreCase))
                {
                    running = false;
                    Console.WriteLine("Exiting application. Have a great day!");
                }
                else
                {
                    Console.WriteLine("Invalid selection. Please try again.");
                }
            }
        }

        // [INLINE DOC: Access Specifiers] Private display helper scoped to Program
        private static void DisplayEmployeeList(List<Employee> employees)
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("No matching employee records found in SQLite.");
                return;
            }

            Console.WriteLine("Stored Employee Records:");
            foreach (Employee emp in employees)
            {
                Console.WriteLine($"{emp.GetEmployeeSummary()} | Monthly Pay: ${emp.CalculatePay():F2}");
            }
        }
    }
}