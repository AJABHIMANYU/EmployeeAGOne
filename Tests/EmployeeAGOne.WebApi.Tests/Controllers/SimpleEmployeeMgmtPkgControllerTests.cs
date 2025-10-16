using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using EmployeeAGOne.Application.Interfaces;
using EmployeeAGOne.WebApi.Controllers;

namespace EmployeeAGOne.WebApi.Tests.Controllers
{
    public class SimpleEmployeeMgmtPkgControllerTests
    {
        private readonly Mock<ISimpleEmployeeMgmtPkgService> _mockService;
        private readonly SimpleEmployeeMgmtPkgController _controller;

        public SimpleEmployeeMgmtPkgControllerTests()
        {
            _mockService = new Mock<ISimpleEmployeeMgmtPkgService>();
            _controller = new SimpleEmployeeMgmtPkgController(_mockService.Object);
        }

        [Fact]
        public async Task LogActionAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;
            string action = "CREATE";
            string details = "Created employee";
            string user = "testUser";

            // Act
            var result = await _controller.LogActionAsync(empId, action, details, user);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.LogActionAsync(empId, action, details, user), Times.Once);
        }

        [Fact]
        public async Task CreateEmployeeAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            string name = "John Doe";
            decimal salary = 50000;
            int deptId = 2;

            // Act
            var result = await _controller.CreateEmployeeAsync(name, salary, deptId);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.CreateEmployeeAsync(name, salary, deptId), Times.Once);
        }

        [Fact]
        public async Task ReadEmployeeAsync_ValidInput_ReturnsOkWithEmployee()
        {
            // Arrange
            int empId = 1;
            var expectedEmployee = new EmployeeDto { EmpId = empId, Name = "John Doe", Salary = 50000, DeptId = 2 };
            _mockService.Setup(s => s.ReadEmployeeAsync(empId)).ReturnsAsync(expectedEmployee);

            // Act
            var result = await _controller.ReadEmployeeAsync(empId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedEmployee, okResult.Value);
            _mockService.Verify(s => s.ReadEmployeeAsync(empId), Times.Once);
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;
            string name = "Jane Doe";
            int deptId = 3;

            // Act
            var result = await _controller.UpdateEmployeeAsync(empId, name, deptId);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.UpdateEmployeeAsync(empId, name, deptId), Times.Once);
        }

        [Fact]
        public async Task DeleteEmployeeAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;

            // Act
            var result = await _controller.DeleteEmployeeAsync(empId);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.DeleteEmployeeAsync(empId), Times.Once);
        }

        [Fact]
        public async Task GiveRaiseAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;
            decimal raiseAmount = 5000;
            string user = "testUser";

            // Act
            var result = await _controller.GiveRaiseAsync(empId, raiseAmount, user);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.GiveRaiseAsync(empId, raiseAmount, user), Times.Once);
        }

        [Fact]
        public async Task CalculateBonusAsync_ValidInput_ReturnsOkWithBonus()
        {
            // Arrange
            int empId = 1;
            decimal expectedBonus = 5000;
            _mockService.Setup(s => s.CalculateBonusAsync(empId)).ReturnsAsync(expectedBonus);

            // Act
            var result = await _controller.CalculateBonusAsync(empId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedBonus, okResult.Value);
            _mockService.Verify(s => s.CalculateBonusAsync(empId), Times.Once);
        }
    }
}
