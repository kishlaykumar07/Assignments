using Microsoft.Extensions.Logging;
using MoneyTransferAPI.DTOs;
using MoneyTransferAPI.Entities;
using MoneyTransferAPI.Exceptions;
using MoneyTransferAPI.Repositories;
using System;
using System.Threading.Tasks;

namespace MoneyTransferAPI.Services
{
    /// <summary>
    /// Service implementation for money transfer operations with atomic transaction support
    /// </summary>
    public class TransferService : ITransferService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TransferService> _logger;

        public TransferService(IUnitOfWork unitOfWork, ILogger<TransferService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        /// <summary>
        /// Transfer money from source account to target account atomically.
        /// Both debit and credit operations are executed within a single database transaction.
        /// If any operation fails, the entire transaction is rolled back.
        /// </summary>
        /// <param name="request">Transfer request details</param>
        /// <returns>Transfer response with transaction details</returns>
        /// <exception cref="ArgumentException">Thrown when validation fails</exception>
        /// <exception cref="InsufficientBalanceException">Thrown when source account has insufficient balance</exception>
        /// <exception cref="InvalidOperationException">Thrown when accounts are invalid or inactive</exception>
        public async Task<TransferResponseDto> TransferMoneyAsync(TransferRequestDto request)
        {
            // Validation
            ValidateTransferRequest(request);

            Transaction transaction = null;
            
            try
            {
                // Begin database transaction to ensure atomicity
                await _unitOfWork.BeginTransactionAsync();

                _logger.LogInformation(
                    "Starting money transfer: {Amount} {Currency} from {SourceAccountId} to {TargetAccountId}",
                    request.Amount, request.Currency, request.SourceAccountId, request.TargetAccountId);

                // Step 1: Retrieve and validate source account
                var sourceAccount = await _unitOfWork.Accounts.GetByIdAsync(request.SourceAccountId);
                if (sourceAccount == null)
                {
                    throw new ArgumentException($"Source account {request.SourceAccountId} not found");
                }

                ValidateAccountStatus(sourceAccount, "Source");

                // Step 2: Retrieve and validate target account
                var targetAccount = await _unitOfWork.Accounts.GetByIdAsync(request.TargetAccountId);
                if (targetAccount == null)
                {
                    throw new ArgumentException($"Target account {request.TargetAccountId} not found");
                }

                ValidateAccountStatus(targetAccount, "Target");

                // Step 3: Validate currency match
                if (sourceAccount.Currency != request.Currency || targetAccount.Currency != request.Currency)
                {
                    throw new ArgumentException("Currency mismatch between accounts and transfer request");
                }

                // Step 4: Check for sufficient balance in source account
                if (sourceAccount.Balance < request.Amount)
                {
                    throw new InsufficientBalanceException(
                        $"Insufficient balance in source account. Available: {sourceAccount.Balance}, Required: {request.Amount}");
                }

                // Step 5: Create transaction record
                transaction = new Transaction
                {
                    TransactionId = Guid.NewGuid(),
                    SourceAccountId = request.SourceAccountId,
                    TargetAccountId = request.TargetAccountId,
                    Amount = request.Amount,
                    Currency = request.Currency,
                    Description = request.Description,
                    Status = "Pending",
                    Timestamp = DateTime.UtcNow
                };

                await _unitOfWork.Transactions.AddAsync(transaction);

                // Step 6: ATOMIC OPERATION - Debit from source account
                sourceAccount.Balance -= request.Amount;
                await _unitOfWork.Accounts.UpdateAsync(sourceAccount);

                _logger.LogInformation(
                    "Debited {Amount} from source account {AccountId}. New balance: {Balance}",
                    request.Amount, sourceAccount.AccountId, sourceAccount.Balance);

                // Step 7: ATOMIC OPERATION - Credit to target account
                targetAccount.Balance += request.Amount;
                await _unitOfWork.Accounts.UpdateAsync(targetAccount);

                _logger.LogInformation(
                    "Credited {Amount} to target account {AccountId}. New balance: {Balance}",
                    request.Amount, targetAccount.AccountId, targetAccount.Balance);

                // Step 8: Update transaction status to Success
                transaction.Status = "Success";
                await _unitOfWork.Transactions.UpdateAsync(transaction);

                // Step 9: Commit the transaction - This ensures atomicity
                // If commit fails, all changes are rolled back
                await _unitOfWork.CommitAsync();

                _logger.LogInformation(
                    "Money transfer completed successfully. Transaction ID: {TransactionId}",
                    transaction.TransactionId);

                // Step 10: Return response
                return new TransferResponseDto
                {
                    TransactionId = transaction.TransactionId,
                    SourceAccountId = sourceAccount.AccountId,
                    TargetAccountId = targetAccount.AccountId,
                    Amount = request.Amount,
                    Currency = request.Currency,
                    Status = transaction.Status,
                    Timestamp = transaction.Timestamp,
                    Description = request.Description,
                    SourceAccountBalance = sourceAccount.Balance,
                    TargetAccountBalance = targetAccount.Balance
                };
            }
            catch (Exception ex)
            {
                // Rollback transaction on any error to ensure atomicity
                await _unitOfWork.RollbackAsync();

                // Update transaction status to Failed if transaction was created
                if (transaction != null)
                {
                    transaction.Status = "Failed";
                    try
                    {
                        await _unitOfWork.BeginTransactionAsync();
                        await _unitOfWork.Transactions.UpdateAsync(transaction);
                        await _unitOfWork.CommitAsync();
                    }
                    catch (Exception rollbackEx)
                    {
                        _logger.LogError(rollbackEx, "Failed to update transaction status to Failed");
                    }
                }

                _logger.LogError(ex, 
                    "Money transfer failed: {Amount} {Currency} from {SourceAccountId} to {TargetAccountId}. Error: {Error}",
                    request.Amount, request.Currency, request.SourceAccountId, request.TargetAccountId, ex.Message);

                throw;
            }
        }

        /// <summary>
        /// Get account balance information
        /// </summary>
        /// <param name="accountId">Account ID</param>
        /// <returns>Account balance details</returns>
        public async Task<AccountBalanceDto> GetAccountBalanceAsync(Guid accountId)
        {
            var account = await _unitOfWork.Accounts.GetByIdAsync(accountId);
            if (account == null)
            {
                throw new ArgumentException($"Account {accountId} not found");
            }

            return new AccountBalanceDto
            {
                AccountId = account.AccountId,
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                Currency = account.Currency,
                AccountHolderName = account.AccountHolderName,
                LastUpdated = account.UpdatedAt
            };
        }

        /// <summary>
        /// Validate transfer request
        /// </summary>
        private void ValidateTransferRequest(TransferRequestDto request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request), "Transfer request cannot be null");
            }

            if (request.SourceAccountId == Guid.Empty)
            {
                throw new ArgumentException("Source account ID is required");
            }

            if (request.TargetAccountId == Guid.Empty)
            {
                throw new ArgumentException("Target account ID is required");
            }

            if (request.SourceAccountId == request.TargetAccountId)
            {
                throw new ArgumentException("Source and target accounts cannot be the same");
            }

            if (request.Amount <= 0)
            {
                throw new ArgumentException("Transfer amount must be greater than zero");
            }

            if (string.IsNullOrWhiteSpace(request.Currency))
            {
                throw new ArgumentException("Currency is required");
            }
        }

        /// <summary>
        /// Validate account status
        /// </summary>
        private void ValidateAccountStatus(Account account, string accountType)
        {
            if (account.Status != "Active")
            {
                throw new InvalidOperationException(
                    $"{accountType} account {account.AccountId} is not active. Status: {account.Status}");
            }
        }
    }
}
