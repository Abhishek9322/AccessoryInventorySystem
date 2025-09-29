using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Interfaces
{
    public interface IAssignmentService
    {
        Task<IEnumerable<AssignmentDto>> GetAllAsync();
        Task<AssignmentDto> GetByIdAsync(int id);
        Task<IEnumerable<AssignmentDto>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<AssignmentDto>> GetByAccessoryIdAsync(int accessoryId);
        Task<IEnumerable<AssignmentDto>> GetActiveAssignmentsAsync();
        Task AddAsync(AssignmentDto dto);
        Task UpdateAsync(AssignmentDto dto);
        Task DeleteAsync(int id);
    }
}
