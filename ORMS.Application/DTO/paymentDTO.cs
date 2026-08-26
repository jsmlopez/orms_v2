using System;
using System.Collections.Generic;
using System.Text;

namespace ORMS.Application.DTO
{
    public class PaymentTypeDto
    {
        public int PaymentId { get; set; }
        public string PaymentName { get; set; }
        public string PaymentCode { get; set; }
    }
}