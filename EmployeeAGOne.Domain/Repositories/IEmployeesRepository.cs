using System.Collections.Generic;
using System.Threading.Tasks;
using EmployeeAGOne.Domain.Entities;

namespace EmployeeAGOne.Domain.Repositories
{
    public interface IEmployeesRepository
    {
        Task<Employee> GetByIdAsync(int empId);
        Task<IEnumerable<Employee>> GetAllAsync();
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int empId);
    }
}