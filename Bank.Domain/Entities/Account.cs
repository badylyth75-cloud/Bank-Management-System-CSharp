
using Bank.Domain.Enums;
namespace Bank.Domain.Entities
{
    public class Account
    {
        public int AccountID { get; set; }

        public int ClientID { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public string PinCodeHash { get; set; } = string.Empty;

        public decimal Balance { get; set; }

        public AccountStatus AccountStatus { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        public int CurrencyID { get; set; }

        // Relationships
        public Client Client { get; set; } = null!;

        public Currency Currency { get; set; } = null!;

        public ICollection<Transaction> SourceTransactions { get; set; }
            = new List<Transaction>();

        public ICollection<Transaction> DestinationTransactions { get; set; }
            = new List<Transaction>();
    }
}