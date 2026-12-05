/******************************************************************************
 * Author: Christopher Creamer
 * Date: December 4, 2026
 * Course: SDC320L Advanced Object-Oriented Programming Using C# LAB
 * Purpose: Interface defining a contract for calculating employee compensation.
 ******************************************************************************/

namespace EmployeeManagementApp
{
    // [INLINE DOC: Interface creation] Contract implemented by payable employee types
    public interface IPayable
    {
        decimal CalculatePay();
    }
}