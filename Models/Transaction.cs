using NationalBankManagement.Enums;

namespace NationalBankManagement.Models
{
    internal class Transaction
    {
        public string TransactionNumber { get; set; } = null!;
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public string? Note { get; set; }

        public string AccountNumber { get; set; } = null!;
        public Account Account { get; set; } = null!;
    }
}
