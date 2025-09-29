using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Interfaces
{
    public interface IJwtservice
    {
        string GenerateToken(string userId,string UserName, string role ,string email);
    }
}
