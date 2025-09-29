using Domain.Interfaces;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UnitOfWork :IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IAccessoryRepository Accessories { get; private set; }
        public IEmployeeRepository Employee { get; private set; }
       // public IRequestRepositoy Request {  get; private set; }

        public IAssignmentRepository Assignment { get; private set; }
        //
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Accessories=new AccessoryRepository(context);
            Employee = new EmployeeRepositoy(context);
            Assignment=new AssignmentRepository(context);
          //  Request = new RequestRepository(context);

            //
        }

        public async Task<int>SaveChangesAsync()
            =>await _context.SaveChangesAsync();
        public void Dispose() 
            => _context.Dispose();
    }
}
