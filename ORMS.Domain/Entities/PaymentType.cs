using System;
using System.Collections.Generic;
using System.Text;

namespace ORMS.Domain.Entities
{
    public class PaymentType
    {
        public int PaymentId { get; set; }
        public string PaymentName { get; set; }
        public string PaymentCode { get; set; }
    }
}
