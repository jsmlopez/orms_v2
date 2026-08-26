using ORMS.Application.DTO;
using ORMS.Domain.Entities;
using System.Collections.Generic;

namespace ORMS.Application.Interfaces
{
    public interface ICustomerService
    {
        IEnumerable<CustomerDto> GetAll();
        CustomerDto GetById(int customerId);
        int Add(CustomerDto customer);
        void Update(CustomerDto customer);
        void Delete(int customerId);
    }
}