using System;
using System.Collections.Generic;
using System.Text;

namespace ORMS.Domain.Entities
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectCode { get; set; }
        public string ProjectAddress { get; set; }
        public bool IsActive { get; set; }
    }
}