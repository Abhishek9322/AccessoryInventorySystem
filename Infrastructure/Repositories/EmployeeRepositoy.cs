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
    public class EmployeeRepositoy : Repository<Employee>,IEmployeeRepository
    {

        public EmployeeRepositoy(ApplicationDbContext context):base(context) { }
     
        public async Task<Employee> GetByEmailAsync(string email)
        {

            if (string.IsNullOrWhiteSpace(email))
                return null;

            return await _context.Employees.FirstOrDefaultAsync(e => e.Email.ToLower() == email.ToLower());
        }

       
    }
}
