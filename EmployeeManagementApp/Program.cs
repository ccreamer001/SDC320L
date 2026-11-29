/******************************************************************************
 * Author: Christopher Creamer
 * Date: November 29, 2026
 * Course: SDC320L Advanced Object-Oriented Programming Using C# LAB
 * Purpose: Main entry point for Project Week 3 demonstrating abstraction,
 *          multiple constructors, access specifiers, and polymorphic display.
 ******************************************************************************/

using System;
using System.Collections.Generic;

namespace EmployeeManagementApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================================================");
            Console.WriteLine("Project Week 3 | Abstraction, Constructors, & Access Specifiers");
            Console.WriteLine("Author: Christopher Creamer | Date: 11/29/2026");
            Console.WriteLine("==========================================================================");
            Console.WriteLine("Welcome to the Employee Management System (Week 3)!");
            Console.WriteLine("Instructions: Enter '1' to display all employee summaries and pay,");
            Console.WriteLine("'2' to add a sample salaried employee, or 'Q' to quit.\n");

            JobDetails devDept = new JobDetails("Software Engineering", "Building A, Suite 200");
            JobDetails hrDept = new JobDetails("Human Resources", "Building B, Suite 105");

            // [INLINE DOC: Constructors & Abstraction] Instantiating derived classes via overloaded constructors
            List<Employee> employees = new List<Employee>
            {
                new SalariedEmployee(101, "Sarah Jenkins", devDept, 85000.00m, "ENG-101"),
                new HourlyEmployee(102, "Marcus Vance", hrDept, 24.50m)
            };

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- Employee Management Menu ---");
                Console.WriteLine("1. Display All Employees");
                Console.WriteLine("2. Add Sample Employee");
                Console.WriteLine("Q. Quit Application");
                Console.Write("Select an option: ");

                string input = Console.ReadLine()?.Trim() ?? string.Empty;
                Console.WriteLine();

                if (input == "1")
                {
                    Console.WriteLine("Current Employee Records:");
                    // [INLINE DOC: Abstraction & Access Specifiers] Calling public/abstract members on Employee
                    foreach (Employee emp in employees)
                    {
                        Console.WriteLine($"{emp.GetEmployeeSummary()} | Monthly Pay: ${emp.CalculatePay():F2}");
                    }
                }
                else if (input == "2")
                {
                    JobDetails salesDept = new JobDetails("Sales & Marketing", "Building C, Suite 110");
                    employees.Add(new SalariedEmployee(103, "Elena Rostova", salesDept, 72000.00m));
                    Console.WriteLine("Successfully added new salaried employee!");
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
    }
}