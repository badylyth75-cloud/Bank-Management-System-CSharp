namespace Bank.Application.DTOs.Authentication
{
    public class LoginResultDto
    {
        public bool IsSuccessful { get; set; }

        public int? UserID { get; set; }

        public string? UserName { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
