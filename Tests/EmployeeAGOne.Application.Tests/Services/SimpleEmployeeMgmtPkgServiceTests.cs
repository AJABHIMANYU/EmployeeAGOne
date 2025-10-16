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
    public class SimpleEmployeeMgmtPkgServiceTests
    {
        private readonly Mock<IEmployeesRepository> _mockEmployeesRepository;
        private readonly Mock<IAudit_logRepository> _mockAuditLogRepository;
        private readonly Mock<IEmployee_projectsRepository> _mockEmployeeProjectsRepository;
        private readonly SimpleEmployeeMgmtPkgService _service;

        public SimpleEmployeeMgmtPkgServiceTests()
        {
            _mockEmployeesRepository = new Mock<IEmployeesRepository>();
            _mockAuditLogRepository = new Mock<IAudit_logRepository>();
            _mockEmployeeProjectsRepository = new Mock<IEmployee_projectsRepository>();
            _service = new SimpleEmployeeMgmtPkgService(
                _mockEmployeesRepository.Object,
                _mockAuditLogRepository.Object,
                _mockEmployeeProjectsRepository.Object);
        }

        [Fact]
        public async Task CreateEmployeeAsync_ShouldCreateEmployeeAndLogAction()
        {
            // Arrange
            var name = "John Doe";
            var salary = 50000m;
            var deptId = 1;

            _mockEmployeesRepository.Setup(repo => repo.AddAsync(It.IsAny<Employee>()))
                .Returns(Task.CompletedTask);

            // Act
            await _service.CreateEmployeeAsync(name, salary, deptId);

            // Assert
            _mockEmployeesRepository.Verify(repo => repo.AddAsync(It.Is<Employee>(e => e.Name == name && e.Salary == salary && e.DepartmentId == deptId)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "CREATE" && log.Details.Contains(name))), Times.Once);
        }

        [Fact]
        public async Task CreateEmployeeAsync_ShouldThrowException_WhenSalaryIsNegative()
        {
            // Arrange
            var name = "John Doe";
            var salary = -100m;
            var deptId = 1;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateEmployeeAsync(name, salary, deptId));
        }

        [Fact]
        public async Task ReadEmployeeAsync_ShouldReturnEmployeeDto_WhenEmployeeExists()
        {
            // Arrange
            var empId = 1;
            var employee = new Employee { EmpId = empId, Name = "John Doe", Salary = 50000m, DepartmentId = 1 };

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync(employee);

            // Act
            var result = await _service.ReadEmployeeAsync(empId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(empId, result.EmpId);
            Assert.Equal(employee.Name, result.Name);
            Assert.Equal(employee.Salary, result.Salary);
            Assert.Equal(employee.DepartmentId, result.DepartmentId);
        }

        [Fact]
        public async Task ReadEmployeeAsync_ShouldThrowException_WhenEmployeeDoesNotExist()
        {
            // Arrange
            var empId = 1;

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync((Employee)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.ReadEmployeeAsync(empId));
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ShouldUpdateEmployeeAndLogAction_WhenEmployeeExists()
        {
            // Arrange
            var empId = 1;
            var name = "Jane Doe";
            var deptId = 2;
            var employee = new Employee { EmpId = empId, Name = "John Doe", DepartmentId = 1 };

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync(employee);
            _mockEmployeesRepository.Setup(repo => repo.UpdateAsync(It.IsAny<Employee>())).Returns(Task.CompletedTask);

            // Act
            await _service.UpdateEmployeeAsync(empId, name, deptId);

            // Assert
            _mockEmployeesRepository.Verify(repo => repo.UpdateAsync(It.Is<Employee>(e => e.Name == name && e.DepartmentId == deptId)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "UPDATE" && log.Details.Contains(name))), Times.Once);
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ShouldThrowException_WhenEmployeeDoesNotExist()
        {
            // Arrange
            var empId = 1;
            var name = "Jane Doe";
            var deptId = 2;

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync((Employee)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateEmployeeAsync(empId, name, deptId));
        }

        [Fact]
        public async Task DeleteEmployeeAsync_ShouldDeleteEmployeeAndLogAction_WhenEmployeeExists()
        {
            // Arrange
            var empId = 1;
            var employee = new Employee { EmpId = empId };

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync(employee);
            _mockEmployeesRepository.Setup(repo => repo.DeleteAsync(empId)).Returns(Task.CompletedTask);
            _mockEmployeeProjectsRepository.Setup(repo => repo.DeleteAsync(empId, 0)).Returns(Task.CompletedTask);

            // Act
            await _service.DeleteEmployeeAsync(empId);

            // Assert
            _mockEmployeeProjectsRepository.Verify(repo => repo.DeleteAsync(empId, 0), Times.Once);
            _mockEmployeesRepository.Verify(repo => repo.DeleteAsync(empId), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "DELETE")), Times.Once);
        }

        [Fact]
        public async Task DeleteEmployeeAsync_ShouldThrowException_WhenEmployeeDoesNotExist()
        {
            // Arrange
            var empId = 1;

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync((Employee)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteEmployeeAsync(empId));
        }

        [Fact]
        public async Task GiveRaiseAsync_ShouldIncreaseSalaryAndLogAction_WhenEmployeeExists()
        {
            // Arrange
            var empId = 1;
            var raiseAmount = 5000m;
            var user = "admin";
            var employee = new Employee { EmpId = empId, Name = "John Doe", Salary = 50000m };

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync(employee);
            _mockEmployeesRepository.Setup(repo => repo.UpdateAsync(It.IsAny<Employee>())).Returns(Task.CompletedTask);

            // Act
            await _service.GiveRaiseAsync(empId, raiseAmount, user);

            // Assert
            _mockEmployeesRepository.Verify(repo => repo.UpdateAsync(It.Is<Employee>(e => e.Salary == 55000m)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "RAISE" && log.Details.Contains(raiseAmount.ToString()))), Times.Once);
        }

        [Fact]
        public async Task GiveRaiseAsync_ShouldThrowException_WhenRaiseAmountIsNegative()
        {
            // Arrange
            var empId = 1;
            var raiseAmount = -100m;
            var user = "admin";

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.GiveRaiseAsync(empId, raiseAmount, user));
        }

        [Fact]
        public async Task GiveRaiseAsync_ShouldThrowException_WhenEmployeeDoesNotExist()
        {
            // Arrange
            var empId = 1;
            var raiseAmount = 5000m;
            var user = "admin";

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync((Employee)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.GiveRaiseAsync(empId, raiseAmount, user));
        }

        [Fact]
        public async Task CalculateBonusAsync_ShouldReturnCorrectBonus_WhenEmployeeExists()
        {
            // Arrange
            var empId = 1;
            var employee = new Employee { EmpId = empId, Salary = 60000m };

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync(employee);

            // Act
            var bonus = await _service.CalculateBonusAsync(empId);

            // Assert
            Assert.Equal(6000m, bonus);
        }

        [Fact]
        public async Task CalculateBonusAsync_ShouldReturnZero_WhenEmployeeDoesNotExist()
        {
            // Arrange
            var empId = 1;

            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync((Employee)null);

            // Act
            var bonus = await _service.CalculateBonusAsync(empId);

            // Assert
            Assert.Equal(0, bonus);
        }
    }
}
