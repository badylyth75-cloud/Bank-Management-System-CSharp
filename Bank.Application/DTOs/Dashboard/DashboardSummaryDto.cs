namespace Bank.Application.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int ActiveClients { get; set; }

        public int ActiveUsers { get; set; }

        public int ActiveAccounts { get; set; }

        public int FrozenAccounts { get; set; }

        public int ClosedAccounts { get; set; }

        public int TotalTransactions { get; set; }
    }
}