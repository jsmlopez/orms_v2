using Dapper;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;
using ORMS.Infrastructure.Database;
using System.Collections.Generic;
using System.Transactions;

namespace ORMS.Infrastructure.Repositories
{
    public class OrderReceiptRepository : IOrderReceiptRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public OrderReceiptRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public IEnumerable<OrderReceiptDetail> GetDetailsByOrId(int orId)
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.Query<OrderReceiptDetail>(@"
        SELECT
            orDetID     AS OrDetId,
            orID        AS OrId,
            orDetNumber AS OrDetNumber,
            orDetstatus AS OrDetstatus
        FROM tbl_or_det
        WHERE orID = @OrId
        ORDER BY orDetNumber",
                new { OrId = orId });
        }

        public IEnumerable<OrderReceipt> GetAll()
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.Query<OrderReceipt>(@"
                SELECT
                    orID          AS OrId,
                    orBatchNumber AS OrBatchNumber,
                    orRangeFrom   AS OrRangeFrom,
                    orRangeTo     AS OrRangeTo,
                    orPrefix      AS OrPrefix,
                    orPostfix     AS OrPostfix
                FROM tbl_or");
        }

        public OrderReceipt GetById(int orId)
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.QueryFirstOrDefault<OrderReceipt>(@"
                SELECT
                    orID          AS OrId,
                    orBatchNumber AS OrBatchNumber,
                    orRangeFrom   AS OrRangeFrom,
                    orRangeTo     AS OrRangeTo,
                    orPrefix      AS OrPrefix,
                    orPostfix     AS OrPostfix
                FROM tbl_or
                WHERE orID = @OrId",
                new { OrId = orId });
        }

        public int Add(OrderReceipt orderReceipt)
        {
            using var conn = _connectionFactory.CreateConnection();
            return conn.ExecuteScalar<int>(@"
                INSERT INTO tbl_or (orBatchNumber, orRangeFrom, orRangeTo, orPrefix, orPostfix)
                VALUES (@OrBatchNumber, @OrRangeFrom, @OrRangeTo, @OrPrefix, @OrPostfix);
                SELECT last_insert_rowid();",
                orderReceipt);
        }

        public void Update(OrderReceipt orderReceipt)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Execute(@"
                UPDATE tbl_or SET
                    orBatchNumber = @OrBatchNumber,
                    orRangeFrom = @OrRangeFrom,
                    orRangeTo = @OrRangeTo,
                    orPrefix = @OrPrefix,
                    orPostfix = @OrPostfix
                WHERE orID = @OrId",
                orderReceipt);
        }

        public void Delete(int orId)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Execute("DELETE FROM tbl_or WHERE orID = @OrId",
                new { OrId = orId });
        }
        public bool RangeOverlaps(long rangeFrom, long rangeTo)
        {
            using var conn = _connectionFactory.CreateConnection();
            int count = conn.ExecuteScalar<int>(@"
        SELECT COUNT(*) FROM tbl_or
        WHERE orRangeFrom <= @RangeTo AND orRangeTo >= @RangeFrom",
                new { RangeFrom = rangeFrom, RangeTo = rangeTo });

            return count > 0;
        }

        public int GenerateBooklet(OrderReceipt header, long rangeFrom, long rangeTo, string prefix, string postfix)
        {
            return DBIntegrity.ExecuteInTransaction(_connectionFactory, (conn, transaction) =>
            {
                int newOrId = conn.ExecuteScalar<int>(@"
                    INSERT INTO tbl_or (orBatchNumber, orRangeFrom, orRangeTo, orPrefix, orPostfix)
                    VALUES (@OrBatchNumber, @OrRangeFrom, @OrRangeTo, @OrPrefix, @OrPostfix);
                    SELECT last_insert_rowid();",
                    header,
                    transaction: transaction);

                var details = new List<dynamic>();
                for (long number = rangeFrom; number <= rangeTo; number++)
                {
                    string orDetNumber = $"{prefix}{number:D7}{postfix}";
                    details.Add(new { OrId = newOrId, OrDetNumber = orDetNumber, OrDetstatus = (int)OrDetStatus.Available });
                }

                conn.Execute(@"
            INSERT INTO tbl_or_det (orID, orDetNumber, orDetstatus)
            VALUES (@OrId, @OrDetNumber, @OrDetstatus)",
                    details,
                    transaction: transaction);

                return newOrId;
            });
        }
    }
}