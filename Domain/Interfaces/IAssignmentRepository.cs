using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IAssignmentRepository:IRepository<Assignment>
    {
        Task<IEnumerable<Assignment>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<Assignment>> GetByAccessoryIdAsync(int accessoryId);
        Task<IEnumerable<Assignment>> GetActiveAssignmentsAsync();
    }
}
