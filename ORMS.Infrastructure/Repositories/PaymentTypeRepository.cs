using System.Collections.Generic;
using Dapper;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;
using ORMS.Infrastructure.Database;

namespace ORMS.Infrastructure.Repositories
{
    public class PaymentTypeRepository : IPaymentTypeRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public PaymentTypeRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<PaymentType> GetAll()
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.Query<PaymentType>(@"
                SELECT
                    paymentID   AS PaymentId,
                    paymentName AS PaymentName,
                    paymentCode AS PaymentCode
                FROM tbl_payment_type");
        }

        public PaymentType GetById(int paymentId)
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.QueryFirstOrDefault<PaymentType>(@"
                SELECT
                    paymentID   AS PaymentId,
                    paymentName AS PaymentName,
                    paymentCode AS PaymentCode
                FROM tbl_payment_type
                WHERE paymentID = @PaymentId",
                new { PaymentId = paymentId });
        }

        public int Add(PaymentType paymentType)
        {
            return DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                return conn.ExecuteScalar<int>(@"
                INSERT INTO tbl_payment_type (paymentName, paymentCode)
                VALUES (@PaymentName, @PaymentCode);
                SELECT last_insert_rowid();",
                    paymentType, transaction: transaction);
            });
        }

        public void Update(PaymentType paymentType)
        {
            DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                conn.Execute(@"
                UPDATE tbl_payment_type SET
                    paymentName = @PaymentName,
                    paymentCode = @PaymentCode
                WHERE paymentID = @PaymentId",
                    paymentType, transaction: transaction);
            });
        }

        public void Delete(int paymentId)
        {
            DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                conn.Execute("DELETE FROM tbl_payment_type WHERE paymentID = @PaymentId",
                    new
                    { PaymentId = paymentId }, transaction: transaction);
            });
        }
    }
}