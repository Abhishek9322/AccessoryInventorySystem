using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IUnitOfWork:IDisposable
    {
        IAccessoryRepository Accessories { get; }
        IEmployeeRepository Employee { get; }
       //IRequestRepositoy Request {  get; }
        IAssignmentRepository Assignment { get; }
        Task<int> SaveChangesAsync();

    }
}
