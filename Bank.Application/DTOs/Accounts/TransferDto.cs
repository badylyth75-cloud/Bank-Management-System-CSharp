namespace Bank.Application.DTOs.Accounts
{
    public class TransferDto
    {
        public int SourceAccountID { get; set; }

        public int DestinationAccountID { get; set; }

        public string PinCode { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public int PerformedByUserID { get; set; }

        public string? Description { get; set; }
    }
}