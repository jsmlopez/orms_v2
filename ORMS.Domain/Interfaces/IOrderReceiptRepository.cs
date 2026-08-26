using System.Collections.Generic;
using ORMS.Domain.Entities;

namespace ORMS.Domain.Interfaces
{
    public interface IOrderReceiptRepository
    {
        IEnumerable<OrderReceipt> GetAll();
        OrderReceipt GetById(int orId);
        int Add(OrderReceipt orderReceipt);
        void Update(OrderReceipt orderReceipt);
        void Delete(int orId);

        IEnumerable<OrderReceiptDetail> GetDetailsByOrId(int orId);

        bool RangeOverlaps(long rangeFrom, long rangeTo);
        int GenerateBooklet(OrderReceipt header, long rangeFrom, long rangeTo, string prefix, string postfix);
    }
}
