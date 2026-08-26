using System.Collections.Generic;
using Dapper;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;
using ORMS.Infrastructure.Database;

namespace ORMS.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ProjectRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Project> GetAll()
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.Query<Project>(@"
                SELECT
                    projectID      AS ProjectId,
                    projectName    AS ProjectName,
                    projectCode    AS ProjectCode,
                    projectAddress AS ProjectAddress,
                    isActive       AS IsActive
                FROM tbl_projects");
        }

        public Project GetById(int projectId)
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.QueryFirstOrDefault<Project>(@"
                SELECT
                    projectID      AS ProjectId,
                    projectName    AS ProjectName,
                    projectCode    AS ProjectCode,
                    projectAddress AS ProjectAddress,
                    isActive       AS IsActive
                FROM tbl_projects
                WHERE projectID = @ProjectId",
                new { ProjectId = projectId });
        }

        public int Add(Project project)
        {
            return DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                return conn.ExecuteScalar<int>(@"
                INSERT INTO tbl_projects
                    (projectName, projectCode, projectAddress, isActive)
                VALUES
                    (@ProjectName, @ProjectCode, @ProjectAddress, @IsActive);
                SELECT last_insert_rowid();",
                    project, transaction: transaction);
            });
        }

        public void Update(Project project)
        {
            DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                conn.Execute(@"
                UPDATE tbl_projects SET
                    projectName = @ProjectName,
                    projectCode = @ProjectCode,
                    projectAddress = @ProjectAddress,
                    isActive = @IsActive
                WHERE projectID = @ProjectId",
                    project, transaction: transaction);
            });
        }

        public void Delete(int projectId)
        {
            DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                conn.Execute("DELETE FROM tbl_projects WHERE projectID = @ProjectId",
                    new
                    { ProjectId = projectId }, transaction: transaction);
            });
        }
    }
}