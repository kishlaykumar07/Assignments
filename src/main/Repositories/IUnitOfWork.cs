using System.Threading.Tasks;

namespace MoneyTransferAPI.Repositories
{
    /// <summary>
    /// Unit of Work interface for managing database transactions
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Account repository
        /// </summary>
        IAccountRepository Accounts { get; }

        /// <summary>
        /// Transaction repository
        /// </summary>
        ITransactionRepository Transactions { get; }

        /// <summary>
        /// Begin a database transaction
        /// </summary>
        Task BeginTransactionAsync();

        /// <summary>
        /// Commit the current transaction
        /// </summary>
        Task CommitAsync();

        /// <summary>
        /// Rollback the current transaction
        /// </summary>
        Task RollbackAsync();

        /// <summary>
        /// Save all changes to the database
        /// </summary>
        /// <returns>Number of affected rows</returns>
        Task<int> SaveChangesAsync();
    }
}
