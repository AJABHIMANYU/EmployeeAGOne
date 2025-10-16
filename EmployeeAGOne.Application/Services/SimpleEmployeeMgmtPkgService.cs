/*
 * Copyright © ABB Inc. 2016 -2018
 */
using System;
using System.Threading.Tasks;
using EmployeeAGOne.Application.DTOs;
using EmployeeAGOne.Application.Interfaces;
using EmployeeAGOne.Domain.Entities;
using EmployeeAGOne.Domain.Repositories;

namespace EmployeeAGOne.Application.Services
{
    public class SimpleEmployeeMgmtPkgService : ISimpleEmployeeMgmtPkgService
    {
        private readonly IEmployeesRepository _employeesRepository;
        private readonly IAudit_logRepository _auditLogRepository;
        private readonly IEmployee_projectsRepository _employeeProjectsRepository;

        public SimpleEmployeeMgmtPkgService(IEmployeesRepository employeesRepository, IAudit_logRepository auditLogRepository, IEmployee_projectsRepository employeeProjectsRepository)
        {
            _employeesRepository = employeesRepository;
            _auditLogRepository = auditLogRepository;
            _employeeProjectsRepository = employeeProjectsRepository;
        }

        public async Task LogActionAsync(int empId, string action, string details, string user)
        {
            var auditLog = new AuditLog
            {
                EmpId = empId,
                Action = action,
                Details = details,
                LogDate = DateTime.UtcNow,
                LogUser = user
            };
            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task CreateEmployeeAsync(string name, decimal salary, int deptId)
        {
            if (salary < 0)
            {
                throw new ArgumentException("Salary cannot be negative");
            }

            var employee = new Employee
            {
                Name = name,
                Salary = salary,
                DepartmentId = deptId
            };
            await _employeesRepository.AddAsync(employee);
            await LogActionAsync(employee.EmpId, "CREATE", $"Created employee {name} with salary {salary}", "SYSTEM");
        }

        public async Task<EmployeeDto> ReadEmployeeAsync(int empId)
        {
            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                throw new ArgumentException($"Employee ID {empId} not found");
            }
            return new EmployeeDto
            {
                EmpId = employee.EmpId,
                Name = employee.Name,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId
            };
        }

        public async Task UpdateEmployeeAsync(int empId, string name, int deptId)
        {
            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                throw new ArgumentException($"Employee ID {empId} not found");
            }

            employee.Name = name;
            employee.DepartmentId = deptId;
            await _employeesRepository.UpdateAsync(employee);
            await LogActionAsync(empId, "UPDATE", $"Updated name to {name} and department to {deptId}", "SYSTEM");
        }

        public async Task DeleteEmployeeAsync(int empId)
        {
            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                throw new ArgumentException($"Employee ID {empId} not found");
            }

            await _employeeProjectsRepository.DeleteAsync(empId, 0); // Assuming 0 deletes all projects for the employee
            await _employeesRepository.DeleteAsync(empId);
            await LogActionAsync(empId, "DELETE", "Deleted employee", "SYSTEM");
        }

        public async Task GiveRaiseAsync(int empId, decimal raiseAmount, string user)
        {
            if (raiseAmount < 0)
            {
                throw new ArgumentException("Raise amount cannot be negative");
            }

            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                await LogActionAsync(empId, "ERROR", $"Employee ID {empId} not found", user);
                throw new ArgumentException($"Employee ID {empId} not found");
            }

            employee.Salary += raiseAmount;
            await _employeesRepository.UpdateAsync(employee);
            await LogActionAsync(empId, "RAISE", $"Raised salary for {employee.Name} by {raiseAmount}", user);
        }

        public async Task<decimal> CalculateBonusAsync(int empId)
        {
            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                return 0;
            }

            var bonus = Math.Min(employee.Salary * 0.10m, 5000);
            return bonus;
        }
    }
}