using System.Collections.Generic;
using ORMS.Application.DTO;

namespace ORMS.Application.Interfaces
{
    public interface IParameterService
    {
        IEnumerable<ParameterDTO> GetAll();
        ParameterDTO GetByName(string parameterName);
        bool Save(ParameterDTO dto, out string errorMessage);
        bool Delete(string parameterName, out string errorMessage);
    }
}