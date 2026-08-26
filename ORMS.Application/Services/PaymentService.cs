// ORMS.Application/Services/PaymentService.cs
using System.Collections.Generic;
using System.Linq;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;

namespace ORMS.Application.Services
{
    public class PaymentTypeService : IPaymentTypeService
    {
        private readonly IPaymentTypeRepository _paymentTypeRepository;

        public PaymentTypeService(IPaymentTypeRepository paymentTypeRepository)
        {
            _paymentTypeRepository = paymentTypeRepository;
        }

        public List<PaymentTypeDto> GetAll() =>
            _paymentTypeRepository.GetAll().Select(ToDto).ToList();

        public PaymentTypeDto GetById(int paymentId)
        {
            var paymenttype = _paymentTypeRepository.GetById(paymentId);
            return paymenttype is null ? null : ToDto(paymenttype);
        }

        private static void paymenttypeValidation(PaymentTypeDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.PaymentName))
                throw new System.ArgumentException("Project payment name is required.");
            if (string.IsNullOrWhiteSpace(dto.PaymentCode))
                throw new System.ArgumentException("Project payment code is required.");
        }

        public int Add(PaymentTypeDto paymentTypeDto) => _paymentTypeRepository.Add(ToEntity(paymentTypeDto));
        public void Update(PaymentTypeDto paymentTypeDto) => _paymentTypeRepository.Update(ToEntity(paymentTypeDto));
        public void Delete(int paymentId) => _paymentTypeRepository.Delete(paymentId);

        private static PaymentTypeDto ToDto(PaymentType p) => new PaymentTypeDto
        {
            PaymentId = p.PaymentId,
            PaymentName = p.PaymentName,
            PaymentCode = p.PaymentCode
        };

        private static PaymentType ToEntity(PaymentTypeDto dto) => new PaymentType
        {
            PaymentId = dto.PaymentId,
            PaymentName = dto.PaymentName,
            PaymentCode = dto.PaymentCode
        };
    }
}