using System;

namespace MoneyTransferAPI.Exceptions
{
    /// <summary>
    /// Exception thrown when an account has insufficient balance for a transaction
    /// </summary>
    public class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException()
        {
        }

        public InsufficientBalanceException(string message)
            : base(message)
        {
        }

        public InsufficientBalanceException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
