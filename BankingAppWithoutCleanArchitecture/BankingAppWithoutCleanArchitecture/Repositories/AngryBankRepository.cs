using BankingAppWithoutCleanArchitecture.Data;
using BankingAppWithoutCleanArchitecture.Models;
using System.Collections.Generic;
using System.Linq;

namespace BankingAppWithoutCleanArchitecture.Repositories
{
    // AngryBankRepository charges a 30% fee on transfers (recipient receives 70%)
    public class AngryBankRepository
    {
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
            _context.BankAccounts.Update(account);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var account = GetById(id);
            if (account != null)
            {
                _context.BankAccounts.Remove(account);
                _context.SaveChanges();
            }
        }

        // Transfer funds from one account to another using AngryBank rules
        // AngryBank charges a 30% fee on the transferred amount, so recipient receives 70% of amount
        public void Transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Transfer amount must be positive", nameof(amount));
            if (fromAccountId == toAccountId) throw new InvalidOperationException("Cannot transfer to the same account");

            var from = GetById(fromAccountId);
            var to = GetById(toAccountId);

            if (from == null) throw new InvalidOperationException("Source account not found");
            if (to == null) throw new InvalidOperationException("Destination account not found");

            if (from.Balance < amount) throw new InvalidOperationException("Insufficient funds in source account");

            // Withdraw full amount from source
            from.ApplyWithdrawal(amount);

            // Calculate fee and credited amount
            var fee = Math.Round(amount * 0.30m, 2); // 30% fee
            var credited = amount - fee;

            // Credit destination with amount after fee
            to.ApplyDeposit(credited);

            // Persist changes
            _context.SaveChanges();
        }
    }
}
