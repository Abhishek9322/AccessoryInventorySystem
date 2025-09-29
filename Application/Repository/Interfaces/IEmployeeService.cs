using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto> GetByIdAsync(int id);
        Task<EmployeeDto> GetByEmailAsync(string email);    
        Task AddAsync(EmployeeDto dto);
        Task UpdateAsync(int id,EmployeeDto dto);
        Task DeleteAsync(int id);

    }
}
