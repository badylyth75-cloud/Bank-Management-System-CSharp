
namespace Bank.Domain.Entities
{
    public class Permission
    {
        public int PermissionID { get; set; }

        public string PermissionName { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Relationships
        public ICollection<UserPermission> UserPermissions { get; set; }
            = new List<UserPermission>();
    }
}