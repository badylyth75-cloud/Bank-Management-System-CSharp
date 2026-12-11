
using Bank.Domain.Enums;
namespace Bank.Domain.Entities
{
    public class Transaction
    {
        public long TransactionID { get; set; }

        public TransactionType TransactionType { get; set; }

        public int? SourceAccountID { get; set; }

        public int? DestinationAccountID { get; set; }

        public int? SourceCurrencyID { get; set; }

        public int? DestinationCurrencyID { get; set; }

        public decimal? SourceAmount { get; set; }

        public decimal? DestinationAmount { get; set; }

        public decimal? ExchangeRate { get; set; }

        public decimal? SourceBalanceAfter { get; set; }

        public decimal? DestinationBalanceAfter { get; set; }

        public DateTime TransactionDate { get; set; }

        public int PerformedByUserID { get; set; }

        public string? Description { get; set; }

        // Relationships
        public Account? SourceAccount { get; set; }

        public Account? DestinationAccount { get; set; }

        public Currency? SourceCurrency { get; set; }

        public Currency? DestinationCurrency { get; set; }

        public User PerformedByUser { get; set; } = null!;
    }
}