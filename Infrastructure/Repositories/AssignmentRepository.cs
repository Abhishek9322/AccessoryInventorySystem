using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class AssignmentRepository : Repository<Assignment>, IAssignmentRepository
    {
        public AssignmentRepository(ApplicationDbContext context) : base(context) { }


        public async Task<IEnumerable<Assignment>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Assignments
                 .Include(a => a.Employee)
                 .Include(z => z.Accessory)
                 .Where(a => a.EmployeeId == employeeId)
                 .ToListAsync();

        }
     
        public async Task<IEnumerable<Assignment>> GetActiveAssignmentsAsync()
        {
            return await _context.Assignments
                 .Include(a => a.Employee)
                 .Include(a => a.Accessory)
                 .Where(a => a.Status == "Assigned")
                 .ToListAsync();
        }

        public async Task<IEnumerable<Assignment>> GetByAccessoryIdAsync(int accessoryId)
        {
            return await _context.Assignments
               .Include(x => x.Employee)
               .Include(r => r.Accessory)
               .Include(i => i.AccessoryId == accessoryId)
               .ToListAsync();
        }
    }
}
