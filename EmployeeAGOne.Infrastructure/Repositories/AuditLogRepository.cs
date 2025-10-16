using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EmployeeAGOne.Domain.Entities;
using EmployeeAGOne.Domain.Repositories;
using EmployeeAGOne.Infrastructure;

namespace EmployeeAGOne.Infrastructure.Repositories
{
    public class AuditLogRepository : IAudit_logRepository
    {
        private readonly ApplicationDbContext _context;

        public AuditLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AuditLog> GetByIdAsync(int logId)
        {
            return await _context.AuditLogs.FindAsync(logId);
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            return await _context.AuditLogs.ToListAsync();
        }

        public async Task AddAsync(AuditLog auditLog)
        {
            await _context.AuditLogs.AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AuditLog auditLog)
        {
            _context.AuditLogs.Update(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int logId)
        {
            var auditLog = await GetByIdAsync(logId);
            if (auditLog != null)
            {
                _context.AuditLogs.Remove(auditLog);
                await _context.SaveChangesAsync();
            }
        }
    }
}