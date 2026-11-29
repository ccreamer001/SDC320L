/******************************************************************************
 * Author: Christopher Creamer
 * Date: November 29, 2026
 * Course: SDC320L Advanced Object-Oriented Programming Using C# LAB
 * Purpose: Abstract base class demonstrating abstraction, multiple constructors,
 *          access specifiers, and JobDetails composition.
 ******************************************************************************/

using System;

namespace EmployeeManagementApp
{
    // [INLINE DOC: Abstraction] Abstract base class defines shared contract & state
    public abstract class Employee : IPayable
    {
        // [INLINE DOC: Access Specifiers] Public read access; private/protected write control
        public int EmployeeId { get; private set; }
        public string FullName { get; protected set; }
        public JobDetails JobInfo { get; protected set; }

        // Internal audit tag only needed inside Employee and derived classes
        protected string InternalRecordCode { get; private set; }

        // [INLINE DOC: Constructors] Primary constructor initializing core fields
        protected Employee(int employeeId, string fullName, JobDetails jobInfo, string recordCode)
        {
            EmployeeId = employeeId;
            FullName = string.IsNullOrWhiteSpace(fullName) ? "Unassigned Employee" : fullName.Trim();
            JobInfo = jobInfo ?? throw new ArgumentNullException(nameof(jobInfo));
            InternalRecordCode = string.IsNullOrWhiteSpace(recordCode) ? GenerateDefaultCode(employeeId) : recordCode.Trim();
        }

        // [INLINE DOC: Constructors] Overloaded convenience constructor chaining to primary constructor
        protected Employee(int employeeId, string fullName, JobDetails jobInfo)
            : this(employeeId, fullName, jobInfo, $"EMP-{employeeId}")
        {
        }

        // [INLINE DOC: Access Specifiers] Private helper used only within Employee
        private static string GenerateDefaultCode(int id) => $"STD-{id:D4}";

        public virtual string GetEmployeeSummary()
        {
            return $"ID: {EmployeeId} ({InternalRecordCode}) | Name: {FullName} | {JobInfo}";
        }

        // [INLINE DOC: Abstraction] Forces derived classes to provide specific pay calculation
        public abstract decimal CalculatePay();
    }
}