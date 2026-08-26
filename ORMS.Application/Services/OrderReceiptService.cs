// ORMS.Application/Services/OrderReceiptService.cs
using System.Collections.Generic;
using System.Linq;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;

namespace ORMS.Application.Services
{
    public class OrderReceiptService : IOrderReceiptService
    {
        private readonly IOrderReceiptRepository _orderReceiptRepository;

        public OrderReceiptService(IOrderReceiptRepository orderReceiptRepository)
        {
            _orderReceiptRepository = orderReceiptRepository;
        }
        public List<OrderReceiptDetailDto> GetDetailsByOrId(int orId) =>
            _orderReceiptRepository.GetDetailsByOrId(orId).Select(ToDetailDto).ToList();

        private static OrderReceiptDetailDto ToDetailDto(OrderReceiptDetail d) => new OrderReceiptDetailDto
        {
            OrDetId = d.OrDetId,
            OrId = d.OrId,
            OrDetNumber = d.OrDetNumber,
            Status = (OrDetStatus)d.OrDetstatus
        };
        public int GenerateBooklet(string batchNumber, long rangeFrom, long rangeTo, string prefix, string postfix)
        {
            if (string.IsNullOrWhiteSpace(batchNumber))
                throw new System.ArgumentException("Batch number is required.");

            if (rangeTo < rangeFrom)
                throw new System.ArgumentException("Range 'To' must be greater than or equal to range 'From'.");

            if (rangeFrom.ToString().Length > 7 || rangeTo.ToString().Length > 7)
                throw new System.ArgumentException("OR numbers cannot exceed 7 digits.");

            if (_orderReceiptRepository.RangeOverlaps(rangeFrom, rangeTo))
                throw new System.ArgumentException($"The range {rangeFrom}–{rangeTo} overlaps with an existing booklet.");

            var header = new OrderReceipt
            {
                OrBatchNumber = batchNumber,
                OrRangeFrom = rangeFrom,
                OrRangeTo = rangeTo,
                OrPrefix = prefix,
                OrPostfix = postfix
            };

    return _orderReceiptRepository.GenerateBooklet(header, rangeFrom, rangeTo, prefix, postfix);
}

        public List<OrderReceiptDto> GetAll() =>
            _orderReceiptRepository.GetAll().Select(ToDto).ToList();

        public OrderReceiptDto GetById(int orId)
        {
            var or = _orderReceiptRepository.GetById(orId);
            return or == null ? null : ToDto(or);
        }

        public int Add(OrderReceiptDto dto) => _orderReceiptRepository.Add(ToEntity(dto));
        public void Update(OrderReceiptDto dto) => _orderReceiptRepository.Update(ToEntity(dto));
        public void Delete(int orId) => _orderReceiptRepository.Delete(orId);

        private static OrderReceiptDto ToDto(OrderReceipt o) => new OrderReceiptDto
        {
            OrId = o.OrId,
            OrBatchNumber = o.OrBatchNumber,
            OrRangeFrom = o.OrRangeFrom,
            OrRangeTo = o.OrRangeTo,
            OrPrefix = o.OrPrefix,
            OrPostfix = o.OrPostfix
        };

        private static OrderReceipt ToEntity(OrderReceiptDto dto) => new OrderReceipt
        {
            OrId = dto.OrId,
            OrBatchNumber = dto.OrBatchNumber,
            OrRangeFrom = dto.OrRangeFrom,
            OrRangeTo = dto.OrRangeTo,
            OrPrefix = dto.OrPrefix,
            OrPostfix = dto.OrPostfix
        };
    }
}