

namespace Bank.Domain.Entities
{
    public class UserPermission
    {
        public int UserID { get; set; }

        public int PermissionID { get; set; }

        public DateTime GrantedAt { get; set; }

        public int? GrantedByUserID { get; set; }

        // Relationships
        public User User { get; set; } = null!;

        public Permission Permission { get; set; } = null!;

        public User? GrantedByUser { get; set; }
    }
}