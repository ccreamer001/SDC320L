/******************************************************************************
 * Author: Christopher Creamer
 * Date: December 10, 2026
 * Course: SDC320L Advanced Object-Oriented Programming Using C# LAB
 * Purpose: Abstract base class representing organizational personnel,
 *          demonstrating abstraction, multiple constructors, access specifiers,
 *          and JobDetails composition.
 ******************************************************************************/

using System;

namespace EmployeeManagementApp
{
    // [INLINE DOC: Abstraction] Abstract base class defining shared state and contract
    public abstract class Employee : IPayable
    {
        // [INLINE DOC: Access Specifiers] Controlled write access via private/protected setters
        public int EmployeeId { get; private set; }
        public string FullName { get; protected set; }

        // // COMPOSITION: JobDetails is composed within Employee
        public JobDetails JobInfo { get; protected set; }

        protected string InternalRecordCode { get; private set; }

        // [INLINE DOC: Constructors] Primary constructor initializing core fields
        protected Employee(int employeeId, string fullName, JobDetails jobInfo, string recordCode)
        {
            EmployeeId = employeeId;
            FullName = string.IsNullOrWhiteSpace(fullName) ? "Unassigned Employee" : fullName.Trim();
            JobInfo = jobInfo ?? throw new ArgumentNullException(nameof(jobInfo));
            InternalRecordCode = string.IsNullOrWhiteSpace(recordCode)
                ? GenerateDefaultCode(employeeId)
                : recordCode.Trim();
        }

        // [INLINE DOC: Constructors] Overloaded constructor chaining to primary constructor
        protected Employee(int employeeId, string fullName, JobDetails jobInfo)
            : this(employeeId, fullName, jobInfo, $"EMP-{employeeId}")
        {
        }

        // [INLINE DOC: Access Specifiers] Private helper restricted to Employee
        private static string GenerateDefaultCode(int id) => $"STD-{id:D4}";

        // [INLINE DOC: Access Specifiers] Public read helper for repository persistence
        public string GetRecordCode() => InternalRecordCode;

        // // Virtual method to be overridden in derived classes (Polymorphism)
        public virtual string GetEmployeeSummary()
        {
            return $"ID: {EmployeeId} ({InternalRecordCode}) | Name: {FullName} | {JobInfo}";
        }

        // [INLINE DOC: Abstraction] Abstract method implemented by each derived employee type
        public abstract decimal CalculatePay();
    }
}