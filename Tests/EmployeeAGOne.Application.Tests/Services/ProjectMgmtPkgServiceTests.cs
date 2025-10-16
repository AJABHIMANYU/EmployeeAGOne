using System;
using System.Threading.Tasks;
using EmployeeAGOne.Application.DTOs;
using EmployeeAGOne.Application.Interfaces;
using EmployeeAGOne.Application.Services;
using EmployeeAGOne.Domain.Entities;
using EmployeeAGOne.Domain.Repositories;
using Moq;
using Xunit;

namespace EmployeeAGOne.Application.Tests.Services
{
    public class ProjectMgmtPkgServiceTests
    {
        private readonly Mock<IProjectsRepository> _mockProjectsRepository;
        private readonly Mock<IEmployee_projectsRepository> _mockEmployeeProjectsRepository;
        private readonly Mock<IAudit_logRepository> _mockAuditLogRepository;
        private readonly ProjectMgmtPkgService _service;

        public ProjectMgmtPkgServiceTests()
        {
            _mockProjectsRepository = new Mock<IProjectsRepository>();
            _mockEmployeeProjectsRepository = new Mock<IEmployee_projectsRepository>();
            _mockAuditLogRepository = new Mock<IAudit_logRepository>();
            _service = new ProjectMgmtPkgService(_mockProjectsRepository.Object, _mockEmployeeProjectsRepository.Object, _mockAuditLogRepository.Object);
        }

        [Fact]
        public async Task CreateProjectAsync_ShouldAddProjectAndLogAction()
        {
            // Arrange
            var projectName = "New Project";
            var deptId = 1;
            var project = new Project { ProjectId = 1, ProjectName = projectName, DeptId = deptId };

            _mockProjectsRepository.Setup(repo => repo.AddAsync(It.IsAny<Project>())).Returns(Task.CompletedTask);

            // Act
            await _service.CreateProjectAsync(projectName, deptId);

            // Assert
            _mockProjectsRepository.Verify(repo => repo.AddAsync(It.Is<Project>(p => p.ProjectName == projectName && p.DeptId == deptId)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "CREATE_PROJ" && log.Details.Contains(projectName))), Times.Once);
        }

        [Fact]
        public async Task CreateProjectAsync_ShouldThrowException_WhenProjectNameIsEmpty()
        {
            // Arrange
            var projectName = "";
            var deptId = 1;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateProjectAsync(projectName, deptId));
        }

        [Fact]
        public async Task ReadProjectAsync_ShouldReturnProjectDto_WhenProjectExists()
        {
            // Arrange
            var projectId = 1;
            var project = new Project { ProjectId = projectId, ProjectName = "Existing Project", DeptId = 1 };

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(project);

            // Act
            var result = await _service.ReadProjectAsync(projectId);

            // Assert
            Assert.Equal(projectId, result.ProjectId);
            Assert.Equal(project.ProjectName, result.ProjectName);
            Assert.Equal(project.DeptId, result.DeptId);
        }

        [Fact]
        public async Task ReadProjectAsync_ShouldThrowException_WhenProjectNotFound()
        {
            // Arrange
            var projectId = 1;

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync((Project)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.ReadProjectAsync(projectId));
        }

        [Fact]
        public async Task UpdateProjectAsync_ShouldUpdateProjectAndLogAction_WhenProjectExists()
        {
            // Arrange
            var projectId = 1;
            var projectName = "Updated Project";
            var deptId = 2;
            var project = new Project { ProjectId = projectId, ProjectName = "Old Project", DeptId = 1 };

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(project);
            _mockProjectsRepository.Setup(repo => repo.UpdateAsync(It.IsAny<Project>())).Returns(Task.CompletedTask);

            // Act
            await _service.UpdateProjectAsync(projectId, projectName, deptId);

            // Assert
            _mockProjectsRepository.Verify(repo => repo.UpdateAsync(It.Is<Project>(p => p.ProjectId == projectId && p.ProjectName == projectName && p.DeptId == deptId)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "UPDATE_PROJ" && log.Details.Contains(projectName))), Times.Once);
        }

        [Fact]
        public async Task UpdateProjectAsync_ShouldThrowException_WhenProjectNotFound()
        {
            // Arrange
            var projectId = 1;
            var projectName = "Updated Project";
            var deptId = 2;

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync((Project)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateProjectAsync(projectId, projectName, deptId));
        }

        [Fact]
        public async Task DeleteProjectAsync_ShouldDeleteProjectAndLogAction_WhenProjectExists()
        {
            // Arrange
            var projectId = 1;
            var project = new Project { ProjectId = projectId, ProjectName = "Project to Delete", DeptId = 1 };

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(project);
            _mockProjectsRepository.Setup(repo => repo.DeleteAsync(projectId)).Returns(Task.CompletedTask);
            _mockEmployeeProjectsRepository.Setup(repo => repo.DeleteAsync(projectId)).Returns(Task.CompletedTask);

            // Act
            await _service.DeleteProjectAsync(projectId);

            // Assert
            _mockEmployeeProjectsRepository.Verify(repo => repo.DeleteAsync(projectId), Times.Once);
            _mockProjectsRepository.Verify(repo => repo.DeleteAsync(projectId), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "DELETE_PROJ")), Times.Once);
        }

        [Fact]
        public async Task DeleteProjectAsync_ShouldThrowException_WhenProjectNotFound()
        {
            // Arrange
            var projectId = 1;

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync((Project)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteProjectAsync(projectId));
        }

        [Fact]
        public async Task AssignEmployeeToProjectAsync_ShouldAssignEmployeeAndLogAction()
        {
            // Arrange
            var empId = 1;
            var projectId = 1;
            var employeeProject = new EmployeeProject { EmpId = empId, ProjectId = projectId };

            _mockEmployeeProjectsRepository.Setup(repo => repo.AddAsync(It.IsAny<EmployeeProject>())).Returns(Task.CompletedTask);

            // Act
            await _service.AssignEmployeeToProjectAsync(empId, projectId);

            // Assert
            _mockEmployeeProjectsRepository.Verify(repo => repo.AddAsync(It.Is<EmployeeProject>(ep => ep.EmpId == empId && ep.ProjectId == projectId)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "ASSIGN_EMP" && log.Details.Contains(empId.ToString()))), Times.Once);
        }

        [Fact]
        public async Task RemoveEmployeeFromProjectAsync_ShouldRemoveEmployeeAndLogAction_WhenAssignmentExists()
        {
            // Arrange
            var empId = 1;
            var projectId = 1;
            var employeeProject = new EmployeeProject { EmpId = empId, ProjectId = projectId };

            _mockEmployeeProjectsRepository.Setup(repo => repo.GetByIdAsync(empId, projectId)).ReturnsAsync(employeeProject);
            _mockEmployeeProjectsRepository.Setup(repo => repo.DeleteAsync(empId, projectId)).Returns(Task.CompletedTask);

            // Act
            await _service.RemoveEmployeeFromProjectAsync(empId, projectId);

            // Assert
            _mockEmployeeProjectsRepository.Verify(repo => repo.DeleteAsync(empId, projectId), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "REMOVE_EMP" && log.Details.Contains(empId.ToString()))), Times.Once);
        }

        [Fact]
        public async Task RemoveEmployeeFromProjectAsync_ShouldThrowException_WhenAssignmentNotFound()
        {
            // Arrange
            var empId = 1;
            var projectId = 1;

            _mockEmployeeProjectsRepository.Setup(repo => repo.GetByIdAsync(empId, projectId)).ReturnsAsync((EmployeeProject)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.RemoveEmployeeFromProjectAsync(empId, projectId));
        }
    }
}
