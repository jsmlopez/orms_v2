using System.Collections.Generic;
using System.Linq;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;

namespace ORMS.Application.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public List<ProjectDto> GetAll()
        {
            return _projectRepository.GetAll().Select(ToDto).ToList();
        }

        public ProjectDto GetById(int projectId)
        {
            var project = _projectRepository.GetById(projectId);
            return project == null ? null : ToDto(project);
        }

        private static void projectValidation(ProjectDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ProjectName))
                throw new System.ArgumentException("Project name is required.");
            if (string.IsNullOrWhiteSpace(dto.ProjectCode))
                throw new System.ArgumentException("Project code is required.");
            if (string.IsNullOrWhiteSpace(dto.ProjectAddress))
                throw new System.ArgumentException("Project address is required.");
        }

        public int Add(ProjectDto projectDto) => _projectRepository.Add(ToEntity(projectDto));
        public void Update(ProjectDto projectDto) => _projectRepository.Update(ToEntity(projectDto));
        public void Delete(int projectId) => _projectRepository.Delete(projectId);

        private static ProjectDto ToDto(Project p) => new ProjectDto
        {
            ProjectId = p.ProjectId,
            ProjectName = p.ProjectName,
            ProjectCode = p.ProjectCode,
            ProjectAddress = p.ProjectAddress,
            IsActive = p.IsActive
        };

        private static Project ToEntity(ProjectDto dto) => new Project
        {
            ProjectId = dto.ProjectId,
            ProjectName = dto.ProjectName,
            ProjectCode = dto.ProjectCode,
            ProjectAddress = dto.ProjectAddress,
            IsActive = dto.IsActive
        };
    }
}