using System;
using System.Text;
using System.Collections.Generic;
using ORMS.Domain.Entities;


namespace ORMS.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        IEnumerable<Customer> GetAll();
        Customer GetById(int customerId);
        int Add(Customer customer);
        void Update(Customer customer);
        void Delete(int customerId);
    }
}
