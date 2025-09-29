using Azure.Core;
using Domain.Interfaces;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using AzureRequest = Azure.Core.Request;


namespace Infrastructure.Repositories
{
    public class RequestRepository :Repository<Request> ,IRequestrepository
    {
        public RequestRepository(ApplicationDbContext context):base(context) { }

        public Task AddAsync(Domain.Entities.Request entity)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Domain.Entities.Request>> FindAsync(Expression<Func<Domain.Entities.Request, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public Task<IQueryable<Domain.Entities.Request>> FindByAsync(Expression<Func<Domain.Entities.Request, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public Task<Domain.Entities.Request> FindIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Domain.Entities.Request entity)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<Domain.Entities.Request>> IRepository<Domain.Entities.Request>.GetAllAsync()
        {
            throw new NotImplementedException();
        }

        Task<Domain.Entities.Request> IRepository<Domain.Entities.Request>.GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
