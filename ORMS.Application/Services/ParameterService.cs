using System.Collections.Generic;
using System.Linq;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;

namespace ORMS.Application.Services
{
    public class ParameterService : IParameterService
    {
        private readonly IParameterRepository _parameterRepository;
        private readonly IParameterFormatRepository _parameterformatRepository;
        private readonly IAuditService _auditService;

        public ParameterService(
            IParameterRepository parameterRepository,
            IParameterFormatRepository parameterformatRepository,
            IAuditService auditService)
        {
            _parameterRepository = parameterRepository;
            _parameterformatRepository = parameterformatRepository;
            _auditService = auditService;
        }

        public IEnumerable<ParameterDTO> GetAll()
        {
            return _parameterRepository.GetAll().Select(ToDTO);
        }

        public ParameterDTO GetByName(string parameterName)
        {
            var entity = _parameterRepository.GetByName(parameterName);
            return entity == null ? null : ToDTO(entity);
        }

        public bool Save(ParameterDTO dto, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(dto.ParameterName))
            {
                errorMessage = "Parameter Name can't be null";
                return false;
            }

            if (dto.ImageCheck)
            {
                if (dto.ImageLeft == 0 && dto.ImageTop == 0 && dto.ImageWidth == 0 && dto.ImageHeight == 0)
                {
                    errorMessage = "Please select image details";
                    return false;
                }
            }

            if (dto.TextCheck)
            {
                if (string.IsNullOrWhiteSpace(dto.TextSign) || string.IsNullOrWhiteSpace(dto.TextSeparator))
                {
                    errorMessage = "Please select text details";
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(dto.ParameterFormatName))
            {
                var format = _parameterformatRepository.GetByName(dto.ParameterFormatName);
                dto.ParameterID = format?.ParameterID;
            }
            else
            {
                dto.ParameterID = 1; // "no format" sentinel, matches legacy behavior
            }

            var entity = ToEntity(dto);
            var existing = _parameterRepository.GetByName(dto.ParameterName);

            bool result;
            string auditMessage;

            if (existing != null)
            {
                result = _parameterRepository.Update(entity);
                auditMessage = "Successfully Updated Parameter: " + dto.ParameterName;
            }
            else
            {
                result = _parameterRepository.Add(entity);
                auditMessage = "Successfully Added New Parameter: " + dto.ParameterName;
            }

            if (result)
            {
                _auditService.Log(auditMessage);
            }
            else
            {
                errorMessage = "Unable to save record, please contact your systems administrator";
            }

            return result;
        }

        public bool Delete(string parameterName, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(parameterName))
            {
                errorMessage = "Select Parameter Name first";
                return false;
            }

            var result = _parameterRepository.Delete(parameterName);

            if (result)
            {
                _auditService.Log("Deleted Parameter: " + parameterName);
            }
            else
            {
                errorMessage = "Unable to delete record, please contact your systems administrator";
            }

            return result;
        }

        private ParameterDTO ToDTO(Parameter e)
        {
            return new ParameterDTO
            {
                ParameterName = e.ParameterName,
                ParameterCode = e.ParameterCode,
                AddText = e.AddText,
                ImageCheck = e.ImageCheck,
                ImageLeft = e.ImageLeft,
                ImageTop = e.ImageTop,
                ImageWidth = e.ImageWidth,
                ImageHeight = e.ImageHeight,
                ImageDir = e.ImageDir,
                TextCheck = e.TextCheck,
                TextLeft = e.TextLeft,
                TextTop = e.TextTop,
                TextSign = e.TextSign,
                TextSeparator = e.TextSeparator,
                Time = e.Time,
                Date = e.Date,
                Font = e.Font,
                PtName = e.PtName,
                ParameterID = e.ParameterID
            };
        }

        private Parameter ToEntity(ParameterDTO d)
        {
            return new Parameter
            {
                ParameterName = d.ParameterName,
                ParameterCode = d.ParameterCode,
                AddText = d.AddText,
                ImageCheck = d.ImageCheck,
                ImageLeft = d.ImageLeft,
                ImageTop = d.ImageTop,
                ImageWidth = d.ImageWidth,
                ImageHeight = d.ImageHeight,
                ImageDir = d.ImageDir,
                TextCheck = d.TextCheck,
                TextLeft = d.TextLeft,
                TextTop = d.TextTop,
                TextSign = d.TextSign,
                TextSeparator = d.TextSeparator,
                Time = d.Time,
                Date = d.Date,
                Font = d.Font,
                PtName = d.PtName,
                ParameterID = d.ParameterID
            };
        }
    }
}