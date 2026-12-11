namespace Bank.Application.DTOs.Clients
{
    public class UpdateClientDto
    {
        public int ClientID { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Email { get; set; }
    }
}