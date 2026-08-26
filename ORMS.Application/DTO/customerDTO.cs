using ORMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ORMS.Application.DTO
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string CustomerLastname { get; set; }
        public string CustomerFirstname { get; set; }
        public string CustomerMiddlename { get; set; }
        public string CustomerSuffix { get; set; }
        public string CustomerCode { get; set; }
        public int? ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string CustomerAddress { get; set; }
        public string Comcode { get; set; }
    }
}