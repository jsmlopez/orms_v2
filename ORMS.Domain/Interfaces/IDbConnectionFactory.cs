using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ORMS.Domain.Interfaces
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
