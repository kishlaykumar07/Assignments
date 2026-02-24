using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoneyTransferAPI.Entities
{
    /// <summary>
    /// Transaction entity representing a money transfer transaction
    /// </summary>
    [Table("Transactions")]
    public class Transaction
    {
        /// <summary>
        /// Unique transaction identifier
        /// </summary>
        [Key]
        public Guid TransactionId { get; set; }

        /// <summary>
        /// Source account ID
        /// </summary>
        [Required]
        public Guid SourceAccountId { get; set; }

        /// <summary>
        /// Target account ID
        /// </summary>
        [Required]
        public Guid TargetAccountId { get; set; }

        /// <summary>
        /// Transaction amount
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        /// <summary>
        /// Currency code
        /// </summary>
        [Required]
        [StringLength(3)]
        public string Currency { get; set; }

        /// <summary>
        /// Transaction status (Success, Failed, Pending)
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        /// <summary>
        /// Transaction description
        /// </summary>
        [StringLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// Transaction timestamp
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Navigation property to source account
        /// </summary>
        [ForeignKey("SourceAccountId")]
        public virtual Account SourceAccount { get; set; }

        /// <summary>
        /// Navigation property to target account
        /// </summary>
        [ForeignKey("TargetAccountId")]
        public virtual Account TargetAccount { get; set; }
    }
}
