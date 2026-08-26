using System;
using System.Collections.Generic;
using System.Text;

namespace ORMS.Application.DTO
{
    public class ProjectDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectCode { get; set; }
        public string ProjectAddress { get; set; }
        public bool IsActive { get; set; }
    }
}