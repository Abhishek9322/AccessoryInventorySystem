using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IAccessoryRepository:IRepository<Accessory>
    {
        Task<IEnumerable<Accessory>> GetByConditionAsync(string condition);
        Task<IEnumerable<Accessory>> GetOutOfStockAsync(); 
    }
}
