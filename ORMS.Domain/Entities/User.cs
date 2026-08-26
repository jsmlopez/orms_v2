using System;
using System.Collections.Generic;
using System.Text;

namespace ORMS.Domain.Entities
{
    public class User
    {
        public long UserID { get; set; }
        public string UserName { get; set; }
        public string UserPassword { get; set; }
        public string UserFullname { get; set; }
        public bool IsActive { get; set; }
        public string UserTellerCode { get; set; }
    }
}