using System.Collections.Generic;
using System.Linq;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;

namespace ORMS.Application.Services
{
    public class ParameterFormatService : IParameterFormatService
    {
        private readonly IParameterFormatRepository _formatRepository;

        public ParameterFormatService(IParameterFormatRepository formatRepository)
        {
            _formatRepository = formatRepository;
        }

        public IEnumerable<ParameterFormatDTO> GetAll()
        {
            return _formatRepository.GetAll().Select(f => new ParameterFormatDTO
            {
                ParameterID = f.ParameterID,
                ParameterName = f.ParameterName,
                ParameterStructure = f.ParameterStructure
            });
        }

        public bool Add(ParameterFormatDTO dto, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(dto.ParameterName))
            {
                errorMessage = "Format Name can't be null";
                return false;
            }

            var entity = new ParameterFormat
            {
                ParameterName = dto.ParameterName,
                ParameterStructure = dto.ParameterStructure
            };

            var result = _formatRepository.Add(entity);
            if (!result)
                errorMessage = "Unable to save format";

            return result;
        }

        public bool Delete(int parameterId, out string errorMessage)
        {
            errorMessage = null;
            var result = _formatRepository.Delete(parameterId);
            if (!result)
                errorMessage = "Unable to delete format";

            return result;
        }
    }
}