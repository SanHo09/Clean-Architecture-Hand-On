using BankingApp.Domain.Entities;
using BankingApp.Domain.Interfaces;
using BankingApp.Infrastructure.Data;

namespace BankingApp.Infrastructure.Repositories
{
    /// <summary>
    /// SacamBank repository: charges a 70% fee on transfers (recipient receives 30%).
    /// </summary>
    public class SacamBankRepository : IBankAccountRepository
    {
        private readonly BankingDbContext _context;

        public SacamBankRepository(BankingDbContext context)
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

            // SacamBank charges 70% fee — recipient gets only 30%
            var fee = Math.Round(amount * 0.70m, 2);
            var credited = amount - fee;

            to.ApplyDeposit(credited);
            _context.SaveChanges();
        }
    }
}
