using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoneyTransferAPI.Entities
{
    /// <summary>
    /// Account entity representing a bank account
    /// </summary>
    [Table("Accounts")]
    public class Account
    {
        /// <summary>
        /// Unique account identifier
        /// </summary>
        [Key]
        public Guid AccountId { get; set; }

        /// <summary>
        /// Account number (unique)
        /// </summary>
        [Required]
        [StringLength(20)]
        public string AccountNumber { get; set; }

        /// <summary>
        /// Account holder name
        /// </summary>
        [Required]
        [StringLength(200)]
        public string AccountHolderName { get; set; }

        /// <summary>
        /// Current account balance
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        /// <summary>
        /// Currency code
        /// </summary>
        [Required]
        [StringLength(3)]
        public string Currency { get; set; }

        /// <summary>
        /// Account status (Active, Frozen, Closed)
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        /// <summary>
        /// Created date
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last updated date
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Row version for optimistic concurrency control
        /// </summary>
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
