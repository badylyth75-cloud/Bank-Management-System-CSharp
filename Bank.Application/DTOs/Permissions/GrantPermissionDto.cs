namespace Bank.Application.DTOs.Permissions
{
    public class GrantPermissionDto
    {
        public int UserID { get; set; }

        public int PermissionID { get; set; }

        public int? GrantedByUserID { get; set; }
    }
}