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
    public class DepartmentMgmtPkgServiceTests
    {
        private readonly Mock<IDepartmentsRepository> _mockDepartmentsRepository;
        private readonly Mock<IAudit_logRepository> _mockAuditLogRepository;
        private readonly Mock<IEmployee_projectsRepository> _mockEmployeeProjectsRepository;
        private readonly Mock<IProjectsRepository> _mockProjectsRepository;
        private readonly DepartmentMgmtPkgService _service;

        public DepartmentMgmtPkgServiceTests()
        {
            _mockDepartmentsRepository = new Mock<IDepartmentsRepository>();
            _mockAuditLogRepository = new Mock<IAudit_logRepository>();
            _mockEmployeeProjectsRepository = new Mock<IEmployee_projectsRepository>();
            _mockProjectsRepository = new Mock<IProjectsRepository>();

            _service = new DepartmentMgmtPkgService(
                _mockDepartmentsRepository.Object,
                _mockAuditLogRepository.Object,
                _mockEmployeeProjectsRepository.Object,
                _mockProjectsRepository.Object
            );
        }

        [Fact]
        public async Task LogActionAsync_ShouldCallAddAsyncOnAuditLogRepository()
        {
            // Arrange
            int deptId = 1;
            string action = "CREATE_DEPT";
            string details = "Created department";
            string user = "SYSTEM";

            // Act
            await _service.LogActionAsync(deptId, action, details, user);

            // Assert
            _mockAuditLogRepository.Verify(x => x.AddAsync(It.Is<AuditLog>(
                log => log.DeptId == deptId &&
                       log.Action == action &&
                       log.Details == details &&
                       log.LogUser == user
            )), Times.Once);
        }

        [Fact]
        public async Task CreateDepartmentAsync_ShouldAddDepartmentAndLogAction()
        {
            // Arrange
            string deptName = "HR";
            string location = "New York";
            var department = new Department { DeptId = 1, DeptName = deptName, Location = location };

            _mockDepartmentsRepository.Setup(x => x.AddAsync(It.IsAny<Department>()))
                .Callback<Department>(d => d.DeptId = department.DeptId)
                .Returns(Task.CompletedTask);

            // Act
            await _service.CreateDepartmentAsync(deptName, location);

            // Assert
            _mockDepartmentsRepository.Verify(x => x.AddAsync(It.Is<Department>(
                d => d.DeptName == deptName && d.Location == location
            )), Times.Once);

            _mockAuditLogRepository.Verify(x => x.AddAsync(It.Is<AuditLog>(
                log => log.DeptId == department.DeptId &&
                       log.Action == "CREATE_DEPT" &&
                       log.Details == $"Created department {deptName} at {location}" &&
                       log.LogUser == "SYSTEM"
            )), Times.Once);
        }

        [Fact]
        public async Task ReadDepartmentAsync_ShouldReturnDepartmentDto_WhenDepartmentExists()
        {
            // Arrange
            int deptId = 1;
            var department = new Department { DeptId = deptId, DeptName = "HR", Location = "New York" };

            _mockDepartmentsRepository.Setup(x => x.GetByIdAsync(deptId)).ReturnsAsync(department);

            // Act
            var result = await _service.ReadDepartmentAsync(deptId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(deptId, result.DeptId);
            Assert.Equal(department.DeptName, result.DeptName);
            Assert.Equal(department.Location, result.Location);
        }

        [Fact]
        public async Task ReadDepartmentAsync_ShouldThrowArgumentException_WhenDepartmentDoesNotExist()
        {
            // Arrange
            int deptId = 1;

            _mockDepartmentsRepository.Setup(x => x.GetByIdAsync(deptId)).ReturnsAsync((Department)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.ReadDepartmentAsync(deptId));
        }

        [Fact]
        public async Task UpdateDepartmentAsync_ShouldUpdateDepartmentAndLogAction_WhenDepartmentExists()
        {
            // Arrange
            int deptId = 1;
            string newDeptName = "Finance";
            string newLocation = "Los Angeles";
            var department = new Department { DeptId = deptId, DeptName = "HR", Location = "New York" };

            _mockDepartmentsRepository.Setup(x => x.GetByIdAsync(deptId)).ReturnsAsync(department);

            // Act
            await _service.UpdateDepartmentAsync(deptId, newDeptName, newLocation);

            // Assert
            _mockDepartmentsRepository.Verify(x => x.UpdateAsync(It.Is<Department>(
                d => d.DeptId == deptId && d.DeptName == newDeptName && d.Location == newLocation
            )), Times.Once);

            _mockAuditLogRepository.Verify(x => x.AddAsync(It.Is<AuditLog>(
                log => log.DeptId == deptId &&
                       log.Action == "UPDATE_DEPT" &&
                       log.Details == $"Updated department to {newDeptName} at {newLocation}" &&
                       log.LogUser == "SYSTEM"
            )), Times.Once);
        }

        [Fact]
        public async Task UpdateDepartmentAsync_ShouldThrowArgumentException_WhenDepartmentDoesNotExist()
        {
            // Arrange
            int deptId = 1;
            string newDeptName = "Finance";
            string newLocation = "Los Angeles";

            _mockDepartmentsRepository.Setup(x => x.GetByIdAsync(deptId)).ReturnsAsync((Department)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateDepartmentAsync(deptId, newDeptName, newLocation));
        }

        [Fact]
        public async Task DeleteDepartmentAsync_ShouldDeleteDepartmentAndLogAction_WhenDepartmentExistsAndHasNoEmployees()
        {
            // Arrange
            int deptId = 1;
            var department = new Department { DeptId = deptId, Employees = new List<Employee>(), Projects = new List<Project>() };

            _mockDepartmentsRepository.Setup(x => x.GetByIdAsync(deptId)).ReturnsAsync(department);

            // Act
            await _service.DeleteDepartmentAsync(deptId);

            // Assert
            _mockDepartmentsRepository.Verify(x => x.DeleteAsync(deptId), Times.Once);

            _mockAuditLogRepository.Verify(x => x.AddAsync(It.Is<AuditLog>(
                log => log.DeptId == deptId &&
                       log.Action == "DELETE_DEPT" &&
                       log.Details == "Deleted department" &&
                       log.LogUser == "SYSTEM"
            )), Times.Once);
        }

        [Fact]
        public async Task DeleteDepartmentAsync_ShouldThrowArgumentException_WhenDepartmentDoesNotExist()
        {
            // Arrange
            int deptId = 1;

            _mockDepartmentsRepository.Setup(x => x.GetByIdAsync(deptId)).ReturnsAsync((Department)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteDepartmentAsync(deptId));
        }

        [Fact]
        public async Task DeleteDepartmentAsync_ShouldThrowArgumentException_WhenDepartmentHasExistingEmployees()
        {
            // Arrange
            int deptId = 1;
            var department = new Department { DeptId = deptId, Employees = new List<Employee> { new Employee() } };

            _mockDepartmentsRepository.Setup(x => x.GetByIdAsync(deptId)).ReturnsAsync(department);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteDepartmentAsync(deptId));
        }
    }
}
