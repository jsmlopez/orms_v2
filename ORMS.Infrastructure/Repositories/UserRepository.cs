using System.Collections.Generic;
using System.Data;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;
using ORMS.Infrastructure.Database;
using BCrypt.Net;

namespace ORMS.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UserRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<User> GetAll()
        {
            var users = new List<User>();

            using IDbConnection conn = _connectionFactory.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT userID, userName, userPassword, userFullname, isActive, userTellerCode
                                 FROM tbl_users";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(MapUser(reader));
            }

            return users;
        }

        public User GetByUsername(string username)
        {
            using IDbConnection conn = _connectionFactory.CreateConnection();
            {
                using var cmd = conn.CreateCommand();

                cmd.CommandText = @"SELECT userID, userName, userPassword, userFullname, isActive, userTellerCode
                                     FROM tbl_users WHERE userName = @username";
                var p = cmd.CreateParameter();
                p.ParameterName = "@username";
                p.Value = username;
                cmd.Parameters.Add(p);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapUser(reader);
                }
            }
            return null;
        }

        public User GetById(long userId)
        {
            using IDbConnection conn = _connectionFactory.CreateConnection();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT userID, userName, userPassword, userFullname, isActive, userTellerCode
                                     FROM tbl_users WHERE userID = @userId";
                var p = cmd.CreateParameter();
                p.ParameterName = "@userId";
                p.Value = userId;
                cmd.Parameters.Add(p);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapUser(reader);
                }
            }

            return null;
        }

        public bool ValidateCredentials(string username, string password)
        {
            var user = GetByUsername(username);
            if (user == null || !user.IsActive)
                return false;

            return BCrypt.Net.BCrypt.Verify(password, user.UserPassword);
        }

        public long Add(User user, string plainPassword)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);

            return DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = transaction;
                cmd.CommandText = @"INSERT INTO tbl_users (userName, userPassword, userFullname, isActive, userTellerCode)
                                     VALUES (@userName, @userPassword, @userFullname, @isActive, @userTellerCode);
                                     SELECT last_insert_rowid();";

                AddParam(cmd, "@userName", user.UserName);
                AddParam(cmd, "@userPassword", hashedPassword);
                AddParam(cmd, "@userFullname", user.UserFullname);
                AddParam(cmd, "@isActive", user.IsActive ? 1 : 0);
                AddParam(cmd, "@userTellerCode", user.UserTellerCode);

                var result = cmd.ExecuteScalar();
                return System.Convert.ToInt64(result);
            });
        }

        public void Update(User user, string newPlainPassword)
        {
            DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = transaction;

                if (string.IsNullOrWhiteSpace(newPlainPassword))
                {
                    cmd.CommandText = @"UPDATE tbl_users SET
                                            userName = @userName,
                                            userFullname = @userFullname,
                                            isActive = @isActive,
                                            userTellerCode = @userTellerCode
                                         WHERE userID = @userID";
                }
                else
                {
                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPlainPassword);
                    cmd.CommandText = @"UPDATE tbl_users SET
                                            userName = @userName,
                                            userPassword = @userPassword,
                                            userFullname = @userFullname,
                                            isActive = @isActive,
                                            userTellerCode = @userTellerCode
                                         WHERE userID = @userID";
                    AddParam(cmd, "@userPassword", hashedPassword);
                }

                AddParam(cmd, "@userName", user.UserName);
                AddParam(cmd, "@userFullname", user.UserFullname);
                AddParam(cmd, "@isActive", user.IsActive ? 1 : 0);
                AddParam(cmd, "@userTellerCode", user.UserTellerCode);
                AddParam(cmd, "@userID", user.UserID);

                cmd.ExecuteNonQuery();
            });
        }

        public void Delete(long userId)
        {
            DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = transaction;
                cmd.CommandText = "DELETE FROM tbl_users WHERE userID = @userID";
                AddParam(cmd, "@userID", userId);
                cmd.ExecuteNonQuery();
            });
        }

        private static void AddParam(IDbCommand cmd, string name, object value)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = value ?? System.DBNull.Value;
            cmd.Parameters.Add(p);
        }

        private static User MapUser(IDataRecord reader)
        {
            return new User
            {
                UserID = reader.GetInt64(0),
                UserName = reader.IsDBNull(1) ? null : reader.GetString(1),
                UserPassword = reader.IsDBNull(2) ? null : reader.GetString(2),
                UserFullname = reader.IsDBNull(3) ? null : reader.GetString(3),
                IsActive = reader.GetInt64(4) == 1,
                UserTellerCode = reader.IsDBNull(5) ? null : reader.GetString(5)
            };
        }
    }
}