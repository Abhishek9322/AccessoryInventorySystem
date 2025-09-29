using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Interfaces
{
    public interface IAccessoryService
    {
        Task<AccessoryDto> GetByIdAsync(int id);
        Task<IEnumerable<AccessoryDto>> GetAllAsync();
        Task AddAsync(AccessoryDto dto);
        Task UpdateAsync(AccessoryDto dto);
        Task DeleteAsync(int id);
    }
}
