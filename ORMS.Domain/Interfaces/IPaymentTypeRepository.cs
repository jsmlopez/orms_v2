using System.Collections.Generic;
using ORMS.Domain.Entities;

namespace ORMS.Domain.Interfaces
{
    public interface IPaymentTypeRepository
    {
        IEnumerable<PaymentType> GetAll();
        PaymentType GetById(int paymentId);
        int Add(PaymentType paymentType);
        void Update(PaymentType paymentType);
        void Delete(int paymentId);
    }
}