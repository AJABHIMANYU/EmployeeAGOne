using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using EmployeeAGOne.Application.Interfaces;
using EmployeeAGOne.Application.DTOs;
using EmployeeAGOne.WebApi.Controllers;

namespace EmployeeAGOne.WebApi.Tests.Controllers
{
    public class ProjectMgmtPkgControllerTests
    {
        private readonly Mock<IProjectMgmtPkgService> _mockService;
        private readonly ProjectMgmtPkgController _controller;

        public ProjectMgmtPkgControllerTests()
        {
            _mockService = new Mock<IProjectMgmtPkgService>();
            _controller = new ProjectMgmtPkgController(_mockService.Object);
        }

        [Fact]
        public async Task LogActionAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int projectId = 1;
            string action = "CREATE";
            string details = "Created project";
            string user = "testUser";

            _mockService.Setup(s => s.LogActionAsync(projectId, action, details, user)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.LogActionAsync(projectId, action, details, user);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.LogActionAsync(projectId, action, details, user), Times.Once);
        }

        [Fact]
        public async Task CreateProjectAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            string projectName = "New Project";
            int deptId = 2;

            _mockService.Setup(s => s.CreateProjectAsync(projectName, deptId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.CreateProjectAsync(projectName, deptId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.CreateProjectAsync(projectName, deptId), Times.Once);
        }

        [Fact]
        public async Task ReadProjectAsync_ValidProjectId_ReturnsProjectDto()
        {
            // Arrange
            int projectId = 1;
            var expectedProject = new ProjectDto { ProjectId = projectId, ProjectName = "Test Project", DeptId = 2 };

            _mockService.Setup(s => s.ReadProjectAsync(projectId)).ReturnsAsync(expectedProject);

            // Act
            var result = await _controller.ReadProjectAsync(projectId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedProject, okResult.Value);
            _mockService.Verify(s => s.ReadProjectAsync(projectId), Times.Once);
        }

        [Fact]
        public async Task UpdateProjectAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int projectId = 1;
            string projectName = "Updated Project";
            int deptId = 2;

            _mockService.Setup(s => s.UpdateProjectAsync(projectId, projectName, deptId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.UpdateProjectAsync(projectId, projectName, deptId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.UpdateProjectAsync(projectId, projectName, deptId), Times.Once);
        }

        [Fact]
        public async Task DeleteProjectAsync_ValidProjectId_ReturnsOk()
        {
            // Arrange
            int projectId = 1;

            _mockService.Setup(s => s.DeleteProjectAsync(projectId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteProjectAsync(projectId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.DeleteProjectAsync(projectId), Times.Once);
        }

        [Fact]
        public async Task AssignEmployeeToProjectAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;
            int projectId = 2;

            _mockService.Setup(s => s.AssignEmployeeToProjectAsync(empId, projectId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.AssignEmployeeToProjectAsync(empId, projectId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.AssignEmployeeToProjectAsync(empId, projectId), Times.Once);
        }

        [Fact]
        public async Task RemoveEmployeeFromProjectAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;
            int projectId = 2;

            _mockService.Setup(s => s.RemoveEmployeeFromProjectAsync(empId, projectId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.RemoveEmployeeFromProjectAsync(empId, projectId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.RemoveEmployeeFromProjectAsync(empId, projectId), Times.Once);
        }

        [Fact]
        public async Task ReadProjectAsync_InvalidProjectId_ReturnsBadRequest()
        {
            // Arrange
            int projectId = -1;

            _mockService.Setup(s => s.ReadProjectAsync(projectId)).ThrowsAsync(new System.Exception("Project not found"));

            // Act
            var result = await _controller.ReadProjectAsync(projectId);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            _mockService.Verify(s => s.ReadProjectAsync(projectId), Times.Once);
        }
    }
}
