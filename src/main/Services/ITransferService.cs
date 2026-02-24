using MoneyTransferAPI.DTOs;
using System;
using System.Threading.Tasks;

namespace MoneyTransferAPI.Services
{
    /// <summary>
    /// Service interface for money transfer operations
    /// </summary>
    public interface ITransferService
    {
        /// <summary>
        /// Transfer money from source account to target account atomically
        /// </summary>
        /// <param name="request">Transfer request details</param>
        /// <returns>Transfer response with transaction details</returns>
        Task<TransferResponseDto> TransferMoneyAsync(TransferRequestDto request);

        /// <summary>
        /// Get account balance
        /// </summary>
        /// <param name="accountId">Account ID</param>
        /// <returns>Account balance details</returns>
        Task<AccountBalanceDto> GetAccountBalanceAsync(Guid accountId);
    }
}
