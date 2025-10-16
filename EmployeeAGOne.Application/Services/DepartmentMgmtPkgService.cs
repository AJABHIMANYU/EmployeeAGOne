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
    public class DepartmentMgmtPkgService : IDepartmentMgmtPkgService
    {
        private readonly IDepartmentsRepository _departmentsRepository;
        private readonly IAudit_logRepository _auditLogRepository;
        private readonly IEmployee_projectsRepository _employeeProjectsRepository;
        private readonly IProjectsRepository _projectsRepository;

        public DepartmentMgmtPkgService(IDepartmentsRepository departmentsRepository, IAudit_logRepository auditLogRepository, IEmployee_projectsRepository employeeProjectsRepository, IProjectsRepository projectsRepository)
        {
            _departmentsRepository = departmentsRepository;
            _auditLogRepository = auditLogRepository;
            _employeeProjectsRepository = employeeProjectsRepository;
            _projectsRepository = projectsRepository;
        }

        public async Task LogActionAsync(int deptId, string action, string details, string user)
        {
            var auditLog = new AuditLog
            {
                DeptId = deptId,
                Action = action,
                Details = details,
                LogDate = DateTime.UtcNow,
                LogUser = user
            };
            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task CreateDepartmentAsync(string deptName, string location)
        {
            var department = new Department
            {
                DeptName = deptName,
                Location = location
            };

            await _departmentsRepository.AddAsync(department);
            await LogActionAsync(department.DeptId, "CREATE_DEPT", $"Created department {deptName} at {location}", "SYSTEM");
        }

        public async Task<DepartmentDto> ReadDepartmentAsync(int deptId)
        {
            var department = await _departmentsRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new ArgumentException($"Department ID {deptId} not found");
            }

            return new DepartmentDto
            {
                DeptId = department.DeptId,
                DeptName = department.DeptName,
                Location = department.Location
            };
        }

        public async Task UpdateDepartmentAsync(int deptId, string deptName, string location)
        {
            var department = await _departmentsRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new ArgumentException($"Department ID {deptId} not found");
            }

            department.DeptName = deptName;
            department.Location = location;

            await _departmentsRepository.UpdateAsync(department);
            await LogActionAsync(deptId, "UPDATE_DEPT", $"Updated department to {deptName} at {location}", "SYSTEM");
        }

        public async Task DeleteDepartmentAsync(int deptId)
        {
            var department = await _departmentsRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new ArgumentException($"Department ID {deptId} not found");
            }

            if (department.Employees.Count > 0)
            {
                throw new ArgumentException("Cannot delete department with existing employees");
            }

            foreach (var project in department.Projects)
            {
                await _employeeProjectsRepository.DeleteAsync(project.ProjectId);
                await _projectsRepository.DeleteAsync(project.ProjectId);
            }

            await _departmentsRepository.DeleteAsync(deptId);
            await LogActionAsync(deptId, "DELETE_DEPT", "Deleted department", "SYSTEM");
        }
    }
}