/******************************************************************************
 * Author: Christopher Creamer
 * Date: November 29, 2026
 * Course: SDC320L Advanced Object-Oriented Programming Using C# LAB
 * Purpose: Derived class representing a Salaried Employee with multiple
 *          constructors, access specifiers, and abstract pay implementation.
 ******************************************************************************/

using System;

namespace EmployeeManagementApp
{
    public class SalariedEmployee : Employee
    {
        public decimal AnnualSalary { get; private set; }

        // [INLINE DOC: Constructors] Full constructor with custom record code
        public SalariedEmployee(int employeeId, string fullName, JobDetails jobInfo, decimal annualSalary, string recordCode)
            : base(employeeId, fullName, jobInfo, recordCode)
        {
            AnnualSalary = annualSalary >= 0m ? annualSalary : 0m;
        }

        // [INLINE DOC: Constructors] Overloaded constructor chaining with default salary code
        public SalariedEmployee(int employeeId, string fullName, JobDetails jobInfo, decimal annualSalary)
            : this(employeeId, fullName, jobInfo, annualSalary, $"SAL-{employeeId}")
        {
        }

        public override string GetEmployeeSummary()
        {
            return base.GetEmployeeSummary() + $" | Type: Salaried | Salary: {AnnualSalary:C}/yr";
        }

        // [INLINE DOC: Abstraction] Concrete implementation of abstract base method
        public override decimal CalculatePay()
        {
            return AnnualSalary / 12m;
        }
    }
}