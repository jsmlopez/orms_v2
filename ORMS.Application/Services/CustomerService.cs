using System.Collections.Generic;
using System.Linq;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;

namespace ORMS.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IProjectRepository _projectRepository;

        public CustomerService(ICustomerRepository customerRepository, IProjectRepository projectRepository)
        {
            _customerRepository = customerRepository;
            _projectRepository = projectRepository;
        }

        public IEnumerable<CustomerDto> GetAll()
        {
            var customers = _customerRepository.GetAll();
            var projects = _projectRepository.GetAll().ToDictionary(p => p.ProjectId);

            return customers.Select(c =>
            {
                var dto = ToDto(c);
                if (c.ProjectId.HasValue && projects.TryGetValue(c.ProjectId.Value, out var project))
                    dto.ProjectName = project.ProjectName;
                return dto;
            }).ToList();
        }

        public CustomerDto GetById(int customerId)
        {
            var customer = _customerRepository.GetById(customerId);
            if (customer is null) return null;

            var dto = ToDto(customer);
            if (customer.ProjectId.HasValue)
            {
                var project = _projectRepository.GetById(customer.ProjectId.Value);
                //if project name is null give me null
                dto.ProjectName = project?.ProjectName ;
            }
            return dto;
        }

        //this is intended for "defense in depth" for later purposes; import feature, API, different form of data entry
        private static void customerValidation(CustomerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CustomerFirstname))
                throw new System.ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(dto.CustomerLastname))
                throw new System.ArgumentException("Last name is required.");

            if (string.IsNullOrWhiteSpace(dto.CustomerCode))
                throw new System.ArgumentException("Customer code is required.");

            if (string.IsNullOrWhiteSpace(dto.CustomerAddress))
                throw new System.ArgumentException("Address is required.");

            if (dto.ProjectId == null || dto.ProjectId <= 0)
                throw new System.ArgumentException("A project must be selected.");
        }


        public int Add(CustomerDto customerDto) => _customerRepository.Add(ToEntity(customerDto));
        public void Update(CustomerDto customerDto) => _customerRepository.Update(ToEntity(customerDto));
        public void Delete(int customerId) => _customerRepository.Delete(customerId);

        //cinoconvert ang raw database entity -> DTO na ginagamit ng UI (yung may concatenated nang fullname)
        private static CustomerDto ToDto(Customer c) => new CustomerDto
        {
            CustomerId = c.CustomerId,
            FullName = $"{c.CustomerLastname}, {c.CustomerFirstname} {c.CustomerMiddlename}".Trim(),
            CustomerLastname = c.CustomerLastname,
            CustomerFirstname = c.CustomerFirstname,
            CustomerMiddlename = c.CustomerMiddlename,
            CustomerSuffix = c.CustomerSuffix,
            CustomerCode = c.CustomerCode,
            ProjectId = c.ProjectId,
            CustomerAddress = c.CustomerAddress,
            Comcode = c.Comcode
        };

        //revese convertion sinusubmit ng UI -> repository expects it to saves
        private static Customer ToEntity(CustomerDto dto)
        {
            customerValidation(dto);

            return new Customer
            {

                CustomerId = dto.CustomerId,
                CustomerLastname = dto.CustomerLastname,
                CustomerFirstname = dto.CustomerFirstname,
                CustomerMiddlename = dto.CustomerMiddlename,
                CustomerSuffix = dto.CustomerSuffix,
                CustomerCode = dto.CustomerCode,
                ProjectId = dto.ProjectId,
                CustomerAddress = dto.CustomerAddress,
                Comcode = dto.Comcode
            };
        }
    }
}