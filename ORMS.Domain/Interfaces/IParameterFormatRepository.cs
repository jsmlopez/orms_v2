using System.Collections.Generic;
using ORMS.Domain.Entities;

namespace ORMS.Domain.Interfaces
{
    public interface IParameterFormatRepository
    {
        IEnumerable<ParameterFormat> GetAll();
        ParameterFormat GetById(int parameterId);
        ParameterFormat GetByName(string parameterName);
        bool Add(ParameterFormat parameterFormat);
        bool Delete(int parameterId);
    }
}