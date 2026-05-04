// Added a simple domain model with some business logic baked into the model to demonstrate coupling
using System;

namespace BankingAppWithoutCleanArchitecture.Models
{
    public class BankAccount
    {
        public int Id { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Simple business methods included on the model itself (not ideal for clean architecture)
        public void ApplyDeposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Deposit amount must be positive", nameof(amount));
            Balance += amount;
        }

        public void ApplyWithdrawal(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Withdrawal amount must be positive", nameof(amount));
            if (amount > Balance) throw new InvalidOperationException("Insufficient funds");
            Balance -= amount;
        }
    }
}
