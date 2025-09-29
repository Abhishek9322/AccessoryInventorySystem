using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Interfaces
{
    public interface IRequestService
    {
        Task CreateAsync(RequestDto dto);
        Task UpdateAsync(int id, RequestDto dto);
    }
}
