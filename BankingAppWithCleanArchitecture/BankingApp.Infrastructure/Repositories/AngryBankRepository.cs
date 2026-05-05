using BankingApp.Domain.Entities;
using BankingApp.Domain.Interfaces;
using BankingApp.Infrastructure.Data;

namespace BankingApp.Infrastructure.Repositories
{
    /// <summary>
    /// AngryBank repository: charges a 30% fee on transfers (recipient receives 70%).
    /// AngryBank also requires a minimum balance of $50 at all times as a maintenance fee.
    /// </summary>
    public class AngryBankRepository : IBankAccountRepository
    {
        private const decimal MinimumBalance = 50m;

        private readonly BankingDbContext _context;

        public AngryBankRepository(BankingDbContext context)
        {
            _context = context;
        }

        public IEnumerable<BankAccount> GetAll() => _context.BankAccounts.ToList();

        public BankAccount? GetById(int id) => _context.BankAccounts.FirstOrDefault(a => a.Id == id);

        public BankAccount Add(BankAccount account)
        {
            _context.BankAccounts.Add(account);
            _context.SaveChanges();
            return account;
        }

        public void Update(BankAccount account)
        {
            // Enforce minimum balance on every update (covers withdrawals made via the service)
            EnsureMinimumBalance(account);

            _context.BankAccounts.Update(account);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var account = GetById(id);
            if (account is not null)
            {
                _context.BankAccounts.Remove(account);
                _context.SaveChanges();
            }
        }

        public void Transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Transfer amount must be positive", nameof(amount));
            if (fromAccountId == toAccountId) throw new InvalidOperationException("Cannot transfer to the same account");

            var from = GetById(fromAccountId) ?? throw new InvalidOperationException("Source account not found");
            var to = GetById(toAccountId) ?? throw new InvalidOperationException("Destination account not found");

            from.ApplyWithdrawal(amount);

            // Enforce minimum balance after withdrawal
            EnsureMinimumBalance(from);

            // AngryBank charges 30% fee — recipient gets 70%
            var fee = Math.Round(amount * 0.30m, 2);
            var credited = amount - fee;

            to.ApplyDeposit(credited);
            _context.SaveChanges();
        }

        /// <summary>
        /// Throws if the account balance would fall below the $50 AngryBank maintenance fee.
        /// </summary>
        private static void EnsureMinimumBalance(BankAccount account)
        {
            if (account.Balance < MinimumBalance)
                throw new InvalidOperationException(
                   $"AngryBank requires a minimum balance of {MinimumBalance:C}. " +
                 $"Current balance after this operation would be {account.Balance:C}.");
        }
    }
}
