using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EmployeeAGOne.Application.DTOs;
using EmployeeAGOne.Application.Interfaces;
using EmployeeAGOne.Application.Services;
using EmployeeAGOne.Domain.Repositories;
using Moq;
using Xunit;

namespace EmployeeAGOne.Application.Tests.Services
{
    public class StandaloneServiceTests
    {
        private readonly Mock<IEmployeesRepository> _mockEmployeesRepository;
        private readonly Mock<IProjectsRepository> _mockProjectsRepository;
        private readonly Mock<IDepartmentsRepository> _mockDepartmentsRepository;
        private readonly StandaloneService _standaloneService;

        public StandaloneServiceTests()
        {
            _mockEmployeesRepository = new Mock<IEmployeesRepository>();
            _mockProjectsRepository = new Mock<IProjectsRepository>();
            _mockDepartmentsRepository = new Mock<IDepartmentsRepository>();
            _standaloneService = new StandaloneService(
                _mockEmployeesRepository.Object,
                _mockProjectsRepository.Object,
                _mockDepartmentsRepository.Object);
        }

        [Fact]
        public async Task GetDeptCountAsync_ShouldReturnEmployeeCount_WhenDepartmentExists()
        {
            // Arrange
            int deptId = 1;
            var department = new DepartmentDto
            {
                Employees = new List<EmployeeDto> { new EmployeeDto(), new EmployeeDto() }
            };
            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync(department);

            // Act
            var result = await _standaloneService.GetDeptCountAsync(deptId);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public async Task GetDeptCountAsync_ShouldThrowArgumentException_WhenDepartmentNotFound()
        {
            // Arrange
            int deptId = 1;
            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync((DepartmentDto)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.GetDeptCountAsync(deptId));
        }

        [Fact]
        public async Task GetTotalSalaryAsync_ShouldReturnTotalSalary_WhenDepartmentExists()
        {
            // Arrange
            int deptId = 1;
            var department = new DepartmentDto
            {
                Employees = new List<EmployeeDto> {
                    new EmployeeDto { Salary = 1000 },
                    new EmployeeDto { Salary = 2000 }
                }
            };
            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync(department);

            // Act
            var result = await _standaloneService.GetTotalSalaryAsync(deptId);

            // Assert
            Assert.Equal(3000, result);
        }

        [Fact]
        public async Task GetTotalSalaryAsync_ShouldThrowArgumentException_WhenDepartmentNotFound()
        {
            // Arrange
            int deptId = 1;
            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync((DepartmentDto)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.GetTotalSalaryAsync(deptId));
        }

        [Fact]
        public async Task GetProjectCountAsync_ShouldReturnProjectCount_WhenDepartmentExists()
        {
            // Arrange
            int deptId = 1;
            var department = new DepartmentDto
            {
                Projects = new List<ProjectDto> { new ProjectDto(), new ProjectDto(), new ProjectDto() }
            };
            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync(department);

            // Act
            var result = await _standaloneService.GetProjectCountAsync(deptId);

            // Assert
            Assert.Equal(3, result);
        }

        [Fact]
        public async Task GetProjectCountAsync_ShouldThrowArgumentException_WhenDepartmentNotFound()
        {
            // Arrange
            int deptId = 1;
            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync((DepartmentDto)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.GetProjectCountAsync(deptId));
        }

        [Fact]
        public async Task UpdateDeptSalaryAsync_ShouldUpdateSalaries_WhenDepartmentExistsAndRaiseIsValid()
        {
            // Arrange
            int deptId = 1;
            decimal raisePercentage = 10;
            var employees = new List<EmployeeDto> {
                new EmployeeDto { Salary = 1000 },
                new EmployeeDto { Salary = 2000 }
            };
            var department = new DepartmentDto { Employees = employees };
            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync(department);

            // Act
            await _standaloneService.UpdateDeptSalaryAsync(deptId, raisePercentage);

            // Assert
            Assert.Equal(1100, employees[0].Salary);
            Assert.Equal(2200, employees[1].Salary);
            _mockEmployeesRepository.Verify(repo => repo.UpdateAsync(It.IsAny<EmployeeDto>()), Times.Exactly(2));
        }

        [Fact]
        public async Task UpdateDeptSalaryAsync_ShouldThrowArgumentException_WhenRaisePercentageIsNegative()
        {
            // Arrange
            int deptId = 1;
            decimal raisePercentage = -5;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.UpdateDeptSalaryAsync(deptId, raisePercentage));
        }

        [Fact]
        public async Task UpdateDeptSalaryAsync_ShouldThrowArgumentException_WhenDepartmentNotFound()
        {
            // Arrange
            int deptId = 1;
            decimal raisePercentage = 10;
            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync((DepartmentDto)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.UpdateDeptSalaryAsync(deptId, raisePercentage));
        }

        [Fact]
        public async Task AssignProjectAsync_ShouldAssignProject_WhenEmployeeAndProjectExist()
        {
            // Arrange
            int empId = 1;
            int projectId = 1;
            var employee = new EmployeeDto();
            var project = new ProjectDto();
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync(employee);
            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(project);

            // Act
            await _standaloneService.AssignProjectAsync(empId, projectId);

            // Assert
            _mockProjectsRepository.Verify(repo => repo.AddAsync(It.Is<EmployeeProject>(ep => ep.EmpId == empId && ep.ProjectId == projectId)), Times.Once);
        }

        [Fact]
        public async Task AssignProjectAsync_ShouldThrowArgumentException_WhenEmployeeNotFound()
        {
            // Arrange
            int empId = 1;
            int projectId = 1;
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync((EmployeeDto)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.AssignProjectAsync(empId, projectId));
        }

        [Fact]
        public async Task AssignProjectAsync_ShouldThrowArgumentException_WhenProjectNotFound()
        {
            // Arrange
            int empId = 1;
            int projectId = 1;
            var employee = new EmployeeDto();
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(empId)).ReturnsAsync(employee);
            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync((ProjectDto)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.AssignProjectAsync(empId, projectId));
        }
    }
}
