using System;

namespace MoneyTransferAPI.DTOs
{
    /// <summary>
    /// Data Transfer Object for money transfer response
    /// </summary>
    public class TransferResponseDto
    {
        /// <summary>
        /// Unique transaction ID
        /// </summary>
        public Guid TransactionId { get; set; }

        /// <summary>
        /// Source account ID
        /// </summary>
        public Guid SourceAccountId { get; set; }

        /// <summary>
        /// Target account ID
        /// </summary>
        public Guid TargetAccountId { get; set; }

        /// <summary>
        /// Transferred amount
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Currency code
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Transaction status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Transaction timestamp
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Description or remarks
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Updated balance of source account after transfer
        /// </summary>
        public decimal SourceAccountBalance { get; set; }

        /// <summary>
        /// Updated balance of target account after transfer
        /// </summary>
        public decimal TargetAccountBalance { get; set; }
    }
}
