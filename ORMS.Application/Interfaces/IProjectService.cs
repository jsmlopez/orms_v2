// ORMS.Application/Interfaces/IProjectService.cs
using System.Collections.Generic;
using ORMS.Application.DTO;

namespace ORMS.Application.Interfaces
{
    public interface IProjectService
    {
        List<ProjectDto> GetAll();
        ProjectDto GetById(int projectId);
        int Add(ProjectDto projectDto);
        void Update(ProjectDto projectDto);
        void Delete(int projectId);
    }
}