using Microsoft.EntityFrameworkCore;
using MoneyTransferAPI.Data;
using MoneyTransferAPI.Entities;
using System;
using System.Threading.Tasks;

namespace MoneyTransferAPI.Repositories
{
    /// <summary>
    /// Repository implementation for Transaction operations
    /// </summary>
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Transaction> GetByIdAsync(Guid transactionId)
        {
            return await _context.Transactions
                .Include(t => t.SourceAccount)
                .Include(t => t.TargetAccount)
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);
        }

        public async Task AddAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
        }

        public async Task UpdateAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            await Task.CompletedTask;
        }
    }
}
