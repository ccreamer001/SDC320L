/******************************************************************************
 * Author: Christopher Creamer
 * Date: December 10, 2026
 * Course: SDC320L Advanced Object-Oriented Programming Using C# LAB
 * Purpose: Derived class representing an Hourly Employee with overloaded
 *          constructors, access specifiers, and abstract pay calculation.
 ******************************************************************************/

namespace EmployeeManagementApp
{
    public class HourlyEmployee : Employee
    {
        private const decimal OvertimeMultiplier = 1.5m;
        private const double StandardHours = 40.0;

        public decimal HourlyRate { get; private set; }
        public double HoursWorked { get; private set; }

        // [INLINE DOC: Constructors] Full constructor chaining to base Employee constructor
        public HourlyEmployee(
            int employeeId,
            string fullName,
            JobDetails jobInfo,
            decimal hourlyRate,
            double hoursWorked,
            string recordCode)
            : base(employeeId, fullName, jobInfo, recordCode)
        {
            HourlyRate = hourlyRate >= 0m ? hourlyRate : 0m;
            HoursWorked = hoursWorked >= 0.0 ? hoursWorked : 0.0;
        }

        // [INLINE DOC: Constructors] Overloaded constructor defaulting to 40.0 standard hours
        public HourlyEmployee(int employeeId, string fullName, JobDetails jobInfo, decimal hourlyRate)
            : this(employeeId, fullName, jobInfo, hourlyRate, StandardHours, $"HRL-{employeeId}")
        {
        }

        // [INLINE DOC: Access Specifiers] Public method exposing controlled hour updates
        public void LogAdditionalHours(double extraHours)
        {
            if (extraHours > 0.0)
            {
                HoursWorked += extraHours;
            }
        }

        public override string GetEmployeeSummary()
        {
            return base.GetEmployeeSummary() +
                   $" | Type: Hourly | Rate: {HourlyRate:C}/hr | Hours: {HoursWorked:0.0}";
        }

        // [INLINE DOC: Abstraction] Concrete implementation of abstract CalculatePay()
        public override decimal CalculatePay()
        {
            if (HoursWorked <= StandardHours)
            {
                return (decimal)HoursWorked * HourlyRate;
            }

            decimal regularPay = (decimal)StandardHours * HourlyRate;
            decimal overtimePay = (decimal)(HoursWorked - StandardHours) * HourlyRate * OvertimeMultiplier;
            return regularPay + overtimePay;
        }
    }
}