using ORMS.Domain.Interfaces;
using System;
using System.Data;
using System.Data.SQLite;

namespace ORMS.Infrastructure.Database
{
    public static class DBIntegrity
    {
        // For writes that don't need to return a value (Update, Delete, DeleteBatch, etc.)
        public static void ExecuteInTransaction(IDbConnectionFactory connectionFactory, Action<IDbConnection, IDbTransaction> action)
        {
            using (IDbConnection conn = connectionFactory.CreateConnection())
            {
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        action(conn, transaction);
                        transaction.Commit();
                    }
                    catch (SQLiteException ex)
                    {
                        transaction.Rollback();
                        throw TranslateSqliteException(ex);
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // For writes that need to return something (Add, returning new ID; GenerateBooklet, returning orID)
        public static T ExecuteInTransaction<T>(IDbConnectionFactory connectionFactory, Func<IDbConnection, IDbTransaction, T> action)
        {
            using (IDbConnection conn = connectionFactory.CreateConnection())
            {
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        T result = action(conn, transaction);
                        transaction.Commit();
                        return result;
                    }
                    catch (SQLiteException ex)
                    {
                        transaction.Rollback();
                        throw TranslateSqliteException(ex);
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static Exception TranslateSqliteException(SQLiteException ex)
        {
            switch (ex.ResultCode)
            {
                case SQLiteErrorCode.Constraint:
                    return new DbConstraintException(
                        "This action violates a data rule (e.g. duplicate code, or a linked record that doesn't exist).", ex);

                case SQLiteErrorCode.Busy:
                case SQLiteErrorCode.Locked:
                    return new DbBusyException(
                        "The database is currently in use by another process. Please try again.", ex);

                case SQLiteErrorCode.ReadOnly:
                    return new DbAccessException(
                        "The database file is read-only. Check file permissions.", ex);

                case SQLiteErrorCode.CantOpen:
                case SQLiteErrorCode.NotADb:
                    return new DbAccessException(
                        "The database file could not be opened or is not a valid database.", ex);

                default:
                    return new DbOperationException(
                        $"A database error occurred ({ex.ResultCode}): {ex.Message}", ex);
            }
        }
    }

    // --- Custom exception types, one per failure category ---

    #region SQL Error Codes
    public class DbConstraintException : Exception
    {
        public DbConstraintException(string message, Exception inner) : base(message, inner) { }
    }

    public class DbBusyException : Exception
    {
        public DbBusyException(string message, Exception inner) : base(message, inner) { }
    }

    public class DbAccessException : Exception
    {
        public DbAccessException(string message, Exception inner) : base(message, inner) { }
    }

    public class DbOperationException : Exception
    {
        public DbOperationException(string message, Exception inner) : base(message, inner) { }
    }

    // Thrown manually by repository methods (not translated from SQLiteException)
    // when an optimistic-concurrency check (RowVersion mismatch) fails.
    public class DbConcurrencyException : Exception
    {
        public DbConcurrencyException(string message) : base(message) { }
    }
    #endregion
}