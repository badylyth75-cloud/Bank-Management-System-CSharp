

namespace Bank.Domain.Entities
{
    public class Currency
    {
        public int CurrencyId { get; set; }

        public string CountryName { get; set; } = string.Empty;

        public string CurrencyCode { get; set; } = string.Empty;

        public string CurrencyName { get; set; } = string.Empty;

        public decimal ExchangeRate { get; set; }

        public bool IsActive { get; set; }

        // Relationships
        public ICollection<Account> Accounts { get; set; }
            = new List<Account>();

        public ICollection<Transaction> SourceTransactions { get; set; }
            = new List<Transaction>();

        public ICollection<Transaction> DestinationTransactions { get; set; }
            = new List<Transaction>();
    }
}