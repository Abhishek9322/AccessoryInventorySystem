using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IRequestrepository:IRepository<Request>
    {
        Task<Request> FindIdAsync(int id);
        Task<IQueryable<Request>> FindByAsync(Expression<Func<Request, bool>> predicate);
    }
}
