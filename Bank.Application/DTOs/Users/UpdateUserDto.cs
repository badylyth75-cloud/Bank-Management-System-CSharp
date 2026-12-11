namespace Bank.Application.DTOs.Users
{
    public class UpdateUserDto
    {
        public int UserID { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public string UserName { get; set; } = string.Empty;
    }
}