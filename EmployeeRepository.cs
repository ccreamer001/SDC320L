/******************************************************************************
 * Author: Christopher Creamer
 * Date: December 10, 2026
 * Course: SDC320L Advanced Object-Oriented Programming Using C# LAB
 * Purpose: SQLite repository handling table creation and Create, Read, Update,
 *          and Delete (CRUD) operations for Employee records.
 ******************************************************************************/

using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace EmployeeManagementApp
{
    public class EmployeeRepository
    {
        // [INLINE DOC: Access Specifiers] Private connection string encapsulated inside repository
        private readonly string _connectionString;

        // [INLINE DOC: Constructors] Initializes SQLite connection string and ensures schema exists
        public EmployeeRepository(string dbFilePath = "employees.db")
        {
            _connectionString = $"Data Source={dbFilePath}";
            InitializeDatabase();
        }

        // [INLINE DOC: Access Specifiers] Private helper creating the Employees table if missing
        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string createTableSql = @"
                CREATE TABLE IF NOT EXISTS Employees (
                    EmployeeId INTEGER PRIMARY KEY,
                    FullName TEXT NOT NULL,
                    EmployeeType TEXT NOT NULL,
                    DepartmentName TEXT NOT NULL,
                    OfficeLocation TEXT NOT NULL,
                    CompensationValue REAL NOT NULL,
                    HoursWorked REAL NOT NULL,
                    RecordCode TEXT NOT NULL
                );";

            using var cmd = new SqliteCommand(createTableSql, connection);
            cmd.ExecuteNonQuery();
        }

        public bool CreateEmployee(Employee emp, decimal compensationValue, double hoursWorked = 40.0)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string sql = @"
                INSERT INTO Employees
                    (EmployeeId, FullName, EmployeeType, DepartmentName, OfficeLocation, CompensationValue, HoursWorked, RecordCode)
                VALUES
                    (@Id, @Name, @Type, @Dept, @Loc, @Comp, @Hours, @Code);";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", emp.EmployeeId);
            cmd.Parameters.AddWithValue("@Name", emp.FullName);
            cmd.Parameters.AddWithValue("@Type", emp is HourlyEmployee ? "Hourly" : "Salaried");
            cmd.Parameters.AddWithValue("@Dept", emp.JobInfo.DepartmentName);
            cmd.Parameters.AddWithValue("@Loc", emp.JobInfo.OfficeLocation);
            cmd.Parameters.AddWithValue("@Comp", compensationValue);
            cmd.Parameters.AddWithValue("@Hours", hoursWorked);
            cmd.Parameters.AddWithValue("@Code", emp.GetRecordCode());

            try
            {
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SqliteException ex)
            {
                Console.WriteLine($"Database insert error: {ex.Message}");
                return false;
            }
        }

        public List<Employee> GetEmployees(string? searchFilter = null)
        {
            var results = new List<Employee>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string sql = @"
                SELECT EmployeeId, FullName, EmployeeType, DepartmentName, OfficeLocation, CompensationValue, HoursWorked, RecordCode
                FROM Employees";

            if (!string.IsNullOrWhiteSpace(searchFilter))
            {
                sql += " WHERE LOWER(FullName) LIKE LOWER(@Filter) OR LOWER(DepartmentName) LIKE LOWER(@Filter)";
            }

            sql += " ORDER BY EmployeeId;";

            using var cmd = new SqliteCommand(sql, connection);
            if (!string.IsNullOrWhiteSpace(searchFilter))
            {
                cmd.Parameters.AddWithValue("@Filter", $"%{searchFilter.Trim()}%");
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string name = reader.GetString(1);
                string type = reader.GetString(2);
                string dept = reader.GetString(3);
                string loc = reader.GetString(4);
                decimal comp = reader.GetDecimal(5);
                double hours = reader.GetDouble(6);
                string code = reader.GetString(7);

                var jobDetails = new JobDetails(dept, loc);

                // [INLINE DOC: Abstraction] Rebuilding concrete derived types from SQLite rows
                Employee emp = type == "Hourly"
                    ? new HourlyEmployee(id, name, jobDetails, comp, hours, code)
                    : new SalariedEmployee(id, name, jobDetails, comp, code);

                results.Add(emp);
            }

            return results;
        }

        public bool UpdateEmployee(int employeeId, string newName, string newDept, string newLocation, decimal newCompensation)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string sql = @"
                UPDATE Employees
                SET FullName = @Name,
                    DepartmentName = @Dept,
                    OfficeLocation = @Loc,
                    CompensationValue = @Comp
                WHERE EmployeeId = @Id;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", employeeId);
            cmd.Parameters.AddWithValue("@Name", newName);
            cmd.Parameters.AddWithValue("@Dept", newDept);
            cmd.Parameters.AddWithValue("@Loc", newLocation);
            cmd.Parameters.AddWithValue("@Comp", newCompensation);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteEmployee(int employeeId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string sql = "DELETE FROM Employees WHERE EmployeeId = @Id;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", employeeId);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}