using System.Collections.Generic;
using ORMS.Application.DTO;

namespace ORMS.Application.Interfaces
{
    public interface IPaymentTypeService
    {
        List<PaymentTypeDto> GetAll();
        PaymentTypeDto GetById(int paymentId);
        int Add(PaymentTypeDto paymentTypeDto);
        void Update(PaymentTypeDto paymentTypeDto);
        void Delete(int paymentId);
    }
}