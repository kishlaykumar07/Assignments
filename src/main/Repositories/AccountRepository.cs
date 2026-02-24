using Microsoft.EntityFrameworkCore;
using MoneyTransferAPI.Data;
using MoneyTransferAPI.Entities;
using System;
using System.Threading.Tasks;

namespace MoneyTransferAPI.Repositories
{
    /// <summary>
    /// Repository implementation for Account operations
    /// </summary>
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Account> GetByIdAsync(Guid accountId)
        {
            return await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == accountId);
        }

        public async Task<Account> GetByAccountNumberAsync(string accountNumber)
        {
            return await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
        }

        public async Task UpdateAsync(Account account)
        {
            account.UpdatedAt = DateTime.UtcNow;
            _context.Accounts.Update(account);
            await Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(Guid accountId)
        {
            return await _context.Accounts
                .AnyAsync(a => a.AccountId == accountId);
        }
    }
}
