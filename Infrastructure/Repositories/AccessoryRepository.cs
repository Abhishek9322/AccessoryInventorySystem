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
    public class AccessoryRepository : Repository<Accessory> ,IAccessoryRepository
    {

        public AccessoryRepository(ApplicationDbContext context):base(context) { }

       

        public async Task<IEnumerable<Accessory>> GetByConditionAsync(string condition)
           => await _context.Accessories.Where(a => a.Condition == condition).ToListAsync();

       
        public async Task<IEnumerable<Accessory>> GetOutOfStockAsync()
           =>await _context.Accessories.Where(a=>a.Quantity == 0).ToListAsync();

    }
}
