using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Data.SQLite;
using ORMS.Domain.Interfaces;

namespace ORMS.Infrastructure.Database
{
    public class SqliteConnectionFactory : IDbConnectionFactory
    {
        private static SqliteConnectionFactory _instance;
        private readonly string _connectionString;

        // Constructor is private — nothing outside this class can call `new` on it.
        private SqliteConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        // isang beses lang tatawagin sa Program.cs
        public static void Initialize(string connectionString)
        {
            if (_instance != null)
                throw new InvalidOperationException("SqliteConnectionFactory has already been initialized.");

            _instance = new SqliteConnectionFactory(connectionString);
        }

        // validation kung hindi nag inistialize ang connection
        public static SqliteConnectionFactory Instance
        {
            get
            {
                if (_instance == null)
                    throw new InvalidOperationException("SqliteConnectionFactory has not been initialized. Call Initialize() first.");
                return _instance;
            }
        }

        public IDbConnection CreateConnection()
        {
            var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}