namespace Bank.Application.DTOs.Accounts
{
    public class OpenAccountDto
    {
        public int ClientID { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public string PinCode { get; set; } = string.Empty;

        public int CurrencyID { get; set; }
    }
}