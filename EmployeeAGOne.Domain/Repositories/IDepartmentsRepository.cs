using System.Collections.Generic;
using System.Threading.Tasks;
using EmployeeAGOne.Domain.Entities;

namespace EmployeeAGOne.Domain.Repositories
{
    public interface IDepartmentsRepository
    {
        Task<Department> GetByIdAsync(int deptId);
        Task<IEnumerable<Department>> GetAllAsync();
        Task AddAsync(Department department);
        Task UpdateAsync(Department department);
        Task DeleteAsync(int deptId);
    }
}