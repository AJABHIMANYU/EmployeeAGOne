/*
 * Copyright © ABB Inc. 2016 -2018
 */

using System;
using System.Threading.Tasks;
using EmployeeAGOne.Application.DTOs;
using EmployeeAGOne.Application.Interfaces;
using EmployeeAGOne.Domain.Repositories;

namespace EmployeeAGOne.Application.Services
{
    public class StandaloneService : IStandaloneService
    {
        private readonly IEmployeesRepository _employeesRepository;
        private readonly IProjectsRepository _projectsRepository;
        private readonly IDepartmentsRepository _departmentsRepository;

        public StandaloneService(IEmployeesRepository employeesRepository, IProjectsRepository projectsRepository, IDepartmentsRepository departmentsRepository)
        {
            _employeesRepository = employeesRepository;
            _projectsRepository = projectsRepository;
            _departmentsRepository = departmentsRepository;
        }

        public async Task<int> GetDeptCountAsync(int deptId)
        {
            var department = await _departmentsRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new ArgumentException("Department not found");
            }
            return department.Employees.Count;
        }

        public async Task<decimal> GetTotalSalaryAsync(int deptId)
        {
            var department = await _departmentsRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new ArgumentException("Department not found");
            }
            decimal totalSalary = 0;
            foreach (var employee in department.Employees)
            {
                totalSalary += employee.Salary;
            }
            return totalSalary;
        }

        public async Task<int> GetProjectCountAsync(int deptId)
        {
            var department = await _departmentsRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new ArgumentException("Department not found");
            }
            return department.Projects.Count;
        }

        public async Task UpdateDeptSalaryAsync(int deptId, decimal raisePercentage)
        {
            if (raisePercentage < 0)
            {
                throw new ArgumentException("Raise percentage cannot be negative");
            }

            var department = await _departmentsRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new ArgumentException("Department not found");
            }

            foreach (var employee in department.Employees)
            {
                if (employee.Salary < 0)
                {
                    throw new ArgumentException("Salary cannot be negative");
                }
                employee.Salary *= (1 + raisePercentage / 100);
                await _employeesRepository.UpdateAsync(employee);
            }
        }

        public async Task AssignProjectAsync(int empId, int projectId)
        {
            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                throw new ArgumentException("Employee not found");
            }

            var project = await _projectsRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                throw new ArgumentException("Project not found");
            }

            var employeeProject = new EmployeeProjectDto { EmpId = empId, ProjectId = projectId };
            await _projectsRepository.AddAsync(new EmployeeProject { EmpId = empId, ProjectId = projectId });
        }
    }
}