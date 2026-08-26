using System.Collections.Generic;
using ORMS.Domain.Entities;

namespace ORMS.Domain.Interfaces
{
    public interface IParameterRepository
    {
        IEnumerable<Parameter> GetAll();
        Parameter GetByName(string parameterName);
        bool Add(Parameter parameter);
        bool Update(Parameter parameter);
        bool Delete(string parameterName);
    }
}