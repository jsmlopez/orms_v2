using ORMS.Domain.Interfaces;
using Microsoft.Data.Sqlite;

namespace ORMS.Infrastructure.Repositories
{
    public class AuditRepository : IAuditRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public AuditRepository(IDbConnectionFactory connectionFactory)
        { 
            _connectionFactory = connectionFactory;
        }

        public void Log(string description, long userId)
        {
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO tbl_audit (auditDescription, userID)
                                         VALUES (@description, @userId)";
                    cmd.Parameters.AddWithValue("@description", description ?? "");
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
