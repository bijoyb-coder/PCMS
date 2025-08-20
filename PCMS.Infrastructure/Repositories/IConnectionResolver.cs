using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Infrastructure.Repositories
{
    public interface IConnectionResolver
    {
        string GetConnectionString(string collegeId);
    }
}
