namespace Bank.Application.DTOs.Accounts
{
    public class AccountOperationDto
    {
        public int AccountID { get; set; }

        public string PinCode { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public int PerformedByUserID { get; set; }

        public string? Description { get; set; }
    }
}