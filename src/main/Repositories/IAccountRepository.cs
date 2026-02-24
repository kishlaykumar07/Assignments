using MoneyTransferAPI.Entities;
using System;
using System.Threading.Tasks;

namespace MoneyTransferAPI.Repositories
{
    /// <summary>
    /// Repository interface for Account operations
    /// </summary>
    public interface IAccountRepository
    {
        /// <summary>
        /// Get account by ID
        /// </summary>
        /// <param name="accountId">Account ID</param>
        /// <returns>Account entity</returns>
        Task<Account> GetByIdAsync(Guid accountId);

        /// <summary>
        /// Get account by account number
        /// </summary>
        /// <param name="accountNumber">Account number</param>
        /// <returns>Account entity</returns>
        Task<Account> GetByAccountNumberAsync(string accountNumber);

        /// <summary>
        /// Update account
        /// </summary>
        /// <param name="account">Account entity to update</param>
        Task UpdateAsync(Account account);

        /// <summary>
        /// Check if account exists
        /// </summary>
        /// <param name="accountId">Account ID</param>
        /// <returns>True if exists, false otherwise</returns>
        Task<bool> ExistsAsync(Guid accountId);
    }
}
