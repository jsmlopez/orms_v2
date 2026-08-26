// ORMS.Application/Interfaces/IOrderReceiptService.cs
using System.Collections.Generic;
using ORMS.Application.DTO;

namespace ORMS.Application.Interfaces
{
    public interface IOrderReceiptService
    {
        List<OrderReceiptDto> GetAll();
        OrderReceiptDto GetById(int orId);
        int Add(OrderReceiptDto dto);
        void Update(OrderReceiptDto dto);
        void Delete(int orId);
        List<OrderReceiptDetailDto> GetDetailsByOrId(int orId);
        int GenerateBooklet(string batchNumber, long rangeFrom, long rangeTo, string prefix, string postfix);
    }
}