using System.Collections.Generic;
using ORMS.Domain.Entities;

namespace ORMS.Domain.Interfaces
{
    public interface IProjectRepository
    {
        IEnumerable<Project> GetAll();
        Project GetById(int projectId);
        int Add(Project project);
        void Update(Project project);
        void Delete(int projectId);
    }
}
