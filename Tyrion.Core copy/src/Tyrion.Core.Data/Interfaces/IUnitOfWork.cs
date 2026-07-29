using System;

namespace Tyrion.Core.Data.Interfaces
{
    /// <summary>
    /// Unit of Work interface for managing transactional operations.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Saves all pending changes to the underlying data store.
        /// </summary>
        /// <returns>The number of affected records.</returns>
        int SaveChanges();

        /// <summary>
        /// Begins a new transaction.
        /// </summary>
        void BeginTransaction();

        /// <summary>
        /// Commits the current transaction.
        /// </summary>
        void Commit();

        /// <summary>
        /// Rolls back the current transaction.
        /// </summary>
        void Rollback();
    }
}
