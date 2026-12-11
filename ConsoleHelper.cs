/******************************************************************************
 * Author: Christopher Creamer
 * Date: December 10, 2026
 * Course: SDC320L Advanced Object-Oriented Programming Using C# LAB
 * Purpose: Reusable console helper class for displaying banners, instructions,
 *          and validated user inputs across project milestones.
 ******************************************************************************/

using System;
using System.Globalization;

namespace EmployeeManagementApp
{
    public static class ConsoleHelper
    {
        // [INLINE DOC: Access Specifiers] Public banner method for Week 4 startup
        public static void ShowWeek4Banner(string assignmentTitle, string authorName)
        {
            Console.WriteLine("==========================================================================");
            Console.WriteLine($"Project Week 5 | {assignmentTitle} | Author: {authorName}");
            Console.WriteLine("==========================================================================");
            Console.WriteLine("Welcome to the Employee Management System (Week 4 - SQLite Persistence)!");
            Console.WriteLine("Instructions: Choose a menu option (1-5) to Create, Read, Update, or");
            Console.WriteLine("Delete employee records in SQLite (employees.db), or enter 'Q' to quit.\n");
        }

        public static string ReadRequired(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? val = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(val))
                {
                    return val;
                }
                Console.WriteLine("Value cannot be blank.");
            }
        }

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine()?.Trim(), out int val))
                {
                    return val;
                }
                Console.WriteLine("Please enter a valid whole number.");
            }
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(
                    Console.ReadLine()?.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal val))
                {
                    return val;
                }
                Console.WriteLine("Please enter a valid decimal amount.");
            }
        }
    }
}