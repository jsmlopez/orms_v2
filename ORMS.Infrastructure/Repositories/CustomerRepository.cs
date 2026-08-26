using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using Dapper;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;
using ORMS.Infrastructure.Database;

namespace ORMS.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public CustomerRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Customer> GetAll()
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.Query<Customer>(@"
                SELECT
                    customerID       AS CustomerId,
                    customerLastname AS CustomerLastname,
                    customerFirstname AS CustomerFirstname,
                    customerMiddlename AS CustomerMiddlename,
                    customerSuffix   AS CustomerSuffix,
                    customerCode     AS CustomerCode,
                    projectID        AS ProjectId,
                    customerAddress  AS CustomerAddress,
                    comcode          AS Comcode
                FROM tbl_customers");
        }

        public Customer GetById(int customerId)
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.QueryFirstOrDefault<Customer>(@"
                SELECT
                    customerID       AS CustomerId,
                    customerLastname AS CustomerLastname,
                    customerFirstname AS CustomerFirstname,
                    customerMiddlename AS CustomerMiddlename,
                    customerSuffix   AS CustomerSuffix,
                    customerCode     AS CustomerCode,
                    projectID        AS ProjectId,
                    customerAddress  AS CustomerAddress,
                    comcode          AS Comcode
                FROM tbl_customers
                WHERE customerID = @CustomerId",
                new { CustomerId = customerId });
        }

        public int Add(Customer customer)
        {
            return DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                var newId = conn.ExecuteScalar<int>(@"
                    INSERT INTO tbl_customers
                        (customerLastname, customerFirstname, customerMiddlename, customerSuffix, customerCode, projectID, customerAddress, comcode)
                    VALUES
                        (@CustomerLastname, @CustomerFirstname, @CustomerMiddlename, @CustomerSuffix, @CustomerCode, @ProjectId, @CustomerAddress, @Comcode);
                    SELECT last_insert_rowid();",
                    customer,
                    transaction: transaction);

                return newId;
            });
        }

        public void Update(Customer customer)
        {
            DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                conn.Execute(@"
                UPDATE tbl_customers SET
                    customerLastname = @CustomerLastname,
                    customerFirstname = @CustomerFirstname,
                    customerMiddlename = @CustomerMiddlename,
                    customerSuffix = @CustomerSuffix,
                    customerCode = @CustomerCode,
                    projectID = @ProjectId,
                    customerAddress = @CustomerAddress,
                    comcode = @Comcode
                WHERE customerID = @CustomerId",
                    customer, transaction: transaction);
            });
        }

        public void Delete(int customerId)
        {
            DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                conn.Execute("DELETE FROM tbl_customers WHERE customerID = @CustomerId",
                    new { CustomerId = customerId }, transaction: transaction);
            });
        }
    }
}