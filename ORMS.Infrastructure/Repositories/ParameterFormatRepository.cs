using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;

namespace ORMS.Infrastructure.Repositories
{
    public class ParameterFormatRepository : IParameterFormatRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ParameterFormatRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<ParameterFormat> GetAll()
        {
            var list = new List<ParameterFormat>();
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM tbl_param_format WHERE parameterID != 1 ORDER BY parameterID";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(Map(reader));
                    }
                }
            }
            return list;
        }

        public ParameterFormat GetById(int parameterId)
        {
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM tbl_param_format WHERE parameterID = @id";
                    cmd.Parameters.AddWithValue("@id", parameterId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return Map(reader);
                    }
                }
            }
            return null;
        }

        public ParameterFormat GetByName(string parameterName)
        {
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM tbl_param_format WHERE parameterName = @name";
                    cmd.Parameters.AddWithValue("@name", parameterName);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return Map(reader);
                    }
                }
            }
            return null;
        }

        public bool Add(ParameterFormat pf)
        {
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO tbl_param_format (parameterName, parameterStructure) VALUES (@name, @structure)";
                    cmd.Parameters.AddWithValue("@name", pf.ParameterName ?? "");
                    cmd.Parameters.AddWithValue("@structure", pf.ParameterStructure ?? "");
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Delete(int parameterId)
        {
            using (var conn = (SqliteConnection)_connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM tbl_param_format WHERE parameterID = @id";
                    cmd.Parameters.AddWithValue("@id", parameterId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private ParameterFormat Map(IDataRecord r)
        {
            return new ParameterFormat
            {
                ParameterID = Convert.ToInt32(r["parameterID"]),
                ParameterName = r["parameterName"]?.ToString(),
                ParameterStructure = r["parameterStructure"]?.ToString()
            };
        }
    }
}