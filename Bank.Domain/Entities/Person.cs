namespace Bank.Domain.Entities
{
    public class Person
    {
        public int PersonId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Email { get; set; }

        // Relationships
        public Client? Client { get; set; }

        public User? User { get; set; }
    }
}