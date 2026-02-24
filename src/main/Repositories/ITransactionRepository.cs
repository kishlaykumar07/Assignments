using MoneyTransferAPI.Entities;
using System;
using System.Threading.Tasks;

namespace MoneyTransferAPI.Repositories
{
    /// <summary>
    /// Repository interface for Transaction operations
    /// </summary>
    public interface ITransactionRepository
    {
        /// <summary>
        /// Get transaction by ID
        /// </summary>
        /// <param name="transactionId">Transaction ID</param>
        /// <returns>Transaction entity</returns>
        Task<Transaction> GetByIdAsync(Guid transactionId);

        /// <summary>
        /// Add new transaction
        /// </summary>
        /// <param name="transaction">Transaction entity to add</param>
        Task AddAsync(Transaction transaction);

        /// <summary>
        /// Update transaction
        /// </summary>
        /// <param name="transaction">Transaction entity to update</param>
        Task UpdateAsync(Transaction transaction);
    }
}
