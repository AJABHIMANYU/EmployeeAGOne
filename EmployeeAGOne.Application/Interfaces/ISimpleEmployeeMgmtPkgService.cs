/*
 * Copyright © ABB Inc. 2016 -2018
 */
using System.Threading.Tasks;
using EmployeeAGOne.Application.DTOs;

namespace EmployeeAGOne.Application.Interfaces
{
    public interface ISimpleEmployeeMgmtPkgService
    {
        Task LogActionAsync(int empId, string action, string details, string user);
        Task CreateEmployeeAsync(string name, decimal salary, int deptId);
        Task<EmployeeDto> ReadEmployeeAsync(int empId);
        Task UpdateEmployeeAsync(int empId, string name, int deptId);
        Task DeleteEmployeeAsync(int empId);
        Task GiveRaiseAsync(int empId, decimal raiseAmount, string user);
        Task<decimal> CalculateBonusAsync(int empId);
    }
}