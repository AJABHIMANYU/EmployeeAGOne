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
    public class ProjectMgmtPkgService : IProjectMgmtPkgService
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly IEmployee_projectsRepository _employeeProjectsRepository;
        private readonly IAudit_logRepository _auditLogRepository;

        public ProjectMgmtPkgService(IProjectsRepository projectsRepository, IEmployee_projectsRepository employeeProjectsRepository, IAudit_logRepository auditLogRepository)
        {
            _projectsRepository = projectsRepository;
            _employeeProjectsRepository = employeeProjectsRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task LogActionAsync(int projectId, string action, string details, string user)
        {
            var auditLog = new AuditLog
            {
                ProjectId = projectId,
                Action = action,
                Details = details,
                LogDate = DateTime.UtcNow,
                LogUser = user
            };
            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task CreateProjectAsync(string projectName, int deptId)
        {
            if (string.IsNullOrWhiteSpace(projectName))
                throw new ArgumentException("Project name cannot be empty.");

            var project = new Project
            {
                ProjectName = projectName,
                DeptId = deptId
            };

            await _projectsRepository.AddAsync(project);
            await LogActionAsync(project.ProjectId, "CREATE_PROJ", $"Created project {projectName} in dept {deptId}", "SYSTEM");
        }

        public async Task<ProjectDto> ReadProjectAsync(int projectId)
        {
            var project = await _projectsRepository.GetByIdAsync(projectId);
            if (project == null)
                throw new ArgumentException($"Project ID {projectId} not found");

            return new ProjectDto
            {
                ProjectId = project.ProjectId,
                ProjectName = project.ProjectName,
                DeptId = project.DeptId
            };
        }

        public async Task UpdateProjectAsync(int projectId, string projectName, int deptId)
        {
            var project = await _projectsRepository.GetByIdAsync(projectId);
            if (project == null)
                throw new ArgumentException($"Project ID {projectId} not found");

            project.ProjectName = projectName;
            project.DeptId = deptId;

            await _projectsRepository.UpdateAsync(project);
            await LogActionAsync(projectId, "UPDATE_PROJ", $"Updated project to {projectName} in dept {deptId}", "SYSTEM");
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            var project = await _projectsRepository.GetByIdAsync(projectId);
            if (project == null)
                throw new ArgumentException($"Project ID {projectId} not found");

            await _employeeProjectsRepository.DeleteAsync(projectId);
            await _projectsRepository.DeleteAsync(projectId);
            await LogActionAsync(projectId, "DELETE_PROJ", "Deleted project", "SYSTEM");
        }

        public async Task AssignEmployeeToProjectAsync(int empId, int projectId)
        {
            var employeeProject = new EmployeeProject
            {
                EmpId = empId,
                ProjectId = projectId
            };

            try
            {
                await _employeeProjectsRepository.AddAsync(employeeProject);
                await LogActionAsync(projectId, "ASSIGN_EMP", $"Assigned employee {empId} to project {projectId}", "SYSTEM");
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error assigning employee to project: " + ex.Message);
            }
        }

        public async Task RemoveEmployeeFromProjectAsync(int empId, int projectId)
        {
            var employeeProject = await _employeeProjectsRepository.GetByIdAsync(empId, projectId);
            if (employeeProject == null)
                throw new ArgumentException("Assignment not found");

            await _employeeProjectsRepository.DeleteAsync(empId, projectId);
            await LogActionAsync(projectId, "REMOVE_EMP", $"Removed employee {empId} from project {projectId}", "SYSTEM");
        }
    }
}