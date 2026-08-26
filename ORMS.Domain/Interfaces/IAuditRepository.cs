using System;
using System.Collections.Generic;
using System.Text;

namespace ORMS.Domain.Interfaces
{
    public interface IAuditRepository
    {
        void Log(string desciption, long userId);
    }
}
