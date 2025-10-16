/*
 * Copyright © ABB Inc. 2016 -2018
 */

using System.Threading.Tasks;
using EmployeeAGOne.Application.DTOs;

namespace EmployeeAGOne.Application.Interfaces
{
    public interface IStandaloneService
    {
        Task<int> GetDeptCountAsync(int deptId);
        Task<decimal> GetTotalSalaryAsync(int deptId);
        Task<int> GetProjectCountAsync(int deptId);
        Task UpdateDeptSalaryAsync(int deptId, decimal raisePercentage);
        Task AssignProjectAsync(int empId, int projectId);
    }
}