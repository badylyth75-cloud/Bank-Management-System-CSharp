
namespace Bank.Domain.Entities
{

    public class User
    {

        public int UserID { get; set; }

        public int PersonID { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        // Relationships
        public Person Person { get; set; } = null!;

        public ICollection<UserPermission> UserPermissions { get; set; }
            = new List<UserPermission>();

        public ICollection<UserPermission> PermissionsGrantedByMe { get; set; }
            = new List<UserPermission>();

        public ICollection<LoginHistory> LoginHistory { get; set; }
            = new List<LoginHistory>();

        public ICollection<Transaction> TransactionsPerformed { get; set; }
            = new List<Transaction>();
    }

}
