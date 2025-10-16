using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using EmployeeAGOne.Application.Interfaces;
using EmployeeAGOne.WebApi.Controllers;

namespace EmployeeAGOne.WebApi.Tests.Controllers
{
    public class StandaloneControllerTests
    {
        private readonly Mock<IStandaloneService> _mockService;
        private readonly StandaloneController _controller;

        public StandaloneControllerTests()
        {
            _mockService = new Mock<IStandaloneService>();
            _controller = new StandaloneController(_mockService.Object);
        }

        [Fact]
        public async Task GetDeptCount_ValidDeptId_ReturnsOkResultWithCount()
        {
            // Arrange
            int deptId = 1;
            int expectedCount = 5;
            _mockService.Setup(s => s.GetDeptCountAsync(deptId)).ReturnsAsync(expectedCount);

            // Act
            var result = await _controller.GetDeptCount(deptId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCount, okResult.Value);
            _mockService.Verify(s => s.GetDeptCountAsync(deptId), Times.Once);
        }

        [Fact]
        public async Task GetDeptCount_InvalidDeptId_ReturnsBadRequest()
        {
            // Arrange
            int deptId = -1;

            // Act
            var result = await _controller.GetDeptCount(deptId);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            _mockService.Verify(s => s.GetDeptCountAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetTotalSalary_ValidDeptId_ReturnsOkResultWithTotalSalary()
        {
            // Arrange
            int deptId = 1;
            decimal expectedTotalSalary = 10000m;
            _mockService.Setup(s => s.GetTotalSalaryAsync(deptId)).ReturnsAsync(expectedTotalSalary);

            // Act
            var result = await _controller.GetTotalSalary(deptId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedTotalSalary, okResult.Value);
            _mockService.Verify(s => s.GetTotalSalaryAsync(deptId), Times.Once);
        }

        [Fact]
        public async Task GetTotalSalary_InvalidDeptId_ReturnsBadRequest()
        {
            // Arrange
            int deptId = -1;

            // Act
            var result = await _controller.GetTotalSalary(deptId);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            _mockService.Verify(s => s.GetTotalSalaryAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetProjectCount_ValidDeptId_ReturnsOkResultWithProjectCount()
        {
            // Arrange
            int deptId = 1;
            int expectedProjectCount = 3;
            _mockService.Setup(s => s.GetProjectCountAsync(deptId)).ReturnsAsync(expectedProjectCount);

            // Act
            var result = await _controller.GetProjectCount(deptId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedProjectCount, okResult.Value);
            _mockService.Verify(s => s.GetProjectCountAsync(deptId), Times.Once);
        }

        [Fact]
        public async Task GetProjectCount_InvalidDeptId_ReturnsBadRequest()
        {
            // Arrange
            int deptId = -1;

            // Act
            var result = await _controller.GetProjectCount(deptId);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            _mockService.Verify(s => s.GetProjectCountAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task UpdateDeptSalary_ValidInput_ReturnsNoContent()
        {
            // Arrange
            int deptId = 1;
            decimal raisePercentage = 10m;

            // Act
            var result = await _controller.UpdateDeptSalary(deptId, raisePercentage);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.UpdateDeptSalaryAsync(deptId, raisePercentage), Times.Once);
        }

        [Fact]
        public async Task UpdateDeptSalary_InvalidInput_ReturnsBadRequest()
        {
            // Arrange
            int deptId = -1;
            decimal raisePercentage = -5m;

            // Act
            var result = await _controller.UpdateDeptSalary(deptId, raisePercentage);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            _mockService.Verify(s => s.UpdateDeptSalaryAsync(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }

        [Fact]
        public async Task AssignProject_ValidInput_ReturnsNoContent()
        {
            // Arrange
            int empId = 1;
            int projectId = 1;

            // Act
            var result = await _controller.AssignProject(empId, projectId);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.AssignProjectAsync(empId, projectId), Times.Once);
        }

        [Fact]
        public async Task AssignProject_InvalidInput_ReturnsBadRequest()
        {
            // Arrange
            int empId = -1;
            int projectId = -1;

            // Act
            var result = await _controller.AssignProject(empId, projectId);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            _mockService.Verify(s => s.AssignProjectAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }
    }
}
