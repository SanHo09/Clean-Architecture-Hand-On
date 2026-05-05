namespace BankingApp.Application.DTOs
{
    public class BankAccountDto
    {
        public int Id { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAccountDto
    {
        public string OwnerName { get; set; } = string.Empty;
        public decimal InitialBalance { get; set; }
    }

    public class DepositDto
    {
        public decimal Amount { get; set; }
    }

    public class WithdrawDto
    {
        public decimal Amount { get; set; }
    }

    public class TransferDto
    {
        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
    }
}
