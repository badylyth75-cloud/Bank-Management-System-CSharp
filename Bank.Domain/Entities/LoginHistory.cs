

namespace Bank.Domain.Entities
{
    public class LoginHistory
    {
        public long LoginHistoryID { get; set; }

        public int? UserID { get; set; }

        public string UserNameAttempted { get; set; } = string.Empty;

        public DateTime LoginDate { get; set; }

        public bool IsSuccessful { get; set; }

        // Relationships
        public User? User { get; set; }
    }
}