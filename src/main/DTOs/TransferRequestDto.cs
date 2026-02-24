using System;
using System.ComponentModel.DataAnnotations;

namespace MoneyTransferAPI.DTOs
{
    /// <summary>
    /// Data Transfer Object for money transfer request
    /// </summary>
    public class TransferRequestDto
    {
        /// <summary>
        /// Source account ID from which money will be debited
        /// </summary>
        [Required]
        public Guid SourceAccountId { get; set; }

        /// <summary>
        /// Target account ID to which money will be credited
        /// </summary>
        [Required]
        public Guid TargetAccountId { get; set; }

        /// <summary>
        /// Amount to transfer (must be positive)
        /// </summary>
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        /// <summary>
        /// Currency code (e.g., USD, EUR, INR)
        /// </summary>
        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string Currency { get; set; }

        /// <summary>
        /// Description or remarks for the transfer
        /// </summary>
        [StringLength(500)]
        public string Description { get; set; }
    }
}
