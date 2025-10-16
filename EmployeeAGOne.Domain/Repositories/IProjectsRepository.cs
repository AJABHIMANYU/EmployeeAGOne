using System.Collections.Generic;
using System.Threading.Tasks;
using EmployeeAGOne.Domain.Entities;

namespace EmployeeAGOne.Domain.Repositories
{
    public interface IProjectsRepository
    {
        Task<Project> GetByIdAsync(int projectId);
        Task<IEnumerable<Project>> GetAllAsync();
        Task AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(int projectId);
    }
}