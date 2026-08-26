using System.Collections.Generic;
using ORMS.Application.DTO;

namespace ORMS.Application.Interfaces
{
    public interface IParameterFormatService
    {
        IEnumerable<ParameterFormatDTO> GetAll();
        bool Add(ParameterFormatDTO dto, out string errorMessage);
        bool Delete(int parameterId, out string errorMessage);
    }
}