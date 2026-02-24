using System;

namespace MoneyTransferAPI.DTOs
{
    /// <summary>
    /// Data Transfer Object for account balance information
    /// </summary>
    public class AccountBalanceDto
    {
        /// <summary>
        /// Account ID
        /// </summary>
        public Guid AccountId { get; set; }

        /// <summary>
        /// Account number
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// Current balance
        /// </summary>
        public decimal Balance { get; set; }

        /// <summary>
        /// Currency code
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Account holder name
        /// </summary>
        public string AccountHolderName { get; set; }

        /// <summary>
        /// Last updated timestamp
        /// </summary>
        public DateTime LastUpdated { get; set; }
    }
}
