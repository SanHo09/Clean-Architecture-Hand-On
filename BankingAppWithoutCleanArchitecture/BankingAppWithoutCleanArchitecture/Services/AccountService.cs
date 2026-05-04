using BankingAppWithoutCleanArchitecture.Data;
using BankingAppWithoutCleanArchitecture.Models;
using BankingAppWithoutCleanArchitecture.Repositories;

namespace BankingAppWithoutCleanArchitecture.Services
{
    // Service layer without interface (shows it's still tightly coupled to concrete repository)
    public class AccountService
    {
        private readonly SacamBankRepository _repository;

        public AccountService(BankingDbContext context)
        {
            // Service instantiates SacamBankRepository - direct coupling
            _repository = new SacamBankRepository(context);
        }

        public IEnumerable<BankAccount> GetAllAccounts()
        {
            return _repository.GetAll();
        }

        public BankAccount? GetAccountById(int id)
        {
            return _repository.GetById(id);
        }

        public BankAccount CreateAccount(string ownerName, decimal initialBalance)
        {
            if (string.IsNullOrWhiteSpace(ownerName))
                throw new ArgumentException("Owner name is required", nameof(ownerName));
            
            var account = new BankAccount { OwnerName = ownerName, Balance = initialBalance };
            return _repository.Add(account);
        }

        public void Deposit(int accountId, decimal amount)
        {
            var account = GetAccountById(accountId);
            if (account == null) throw new InvalidOperationException("Account not found");
            
            account.ApplyDeposit(amount);
            _repository.Update(account);
        }

        public void Withdraw(int accountId, decimal amount)
        {
            var account = GetAccountById(accountId);
            if (account == null) throw new InvalidOperationException("Account not found");
            
            account.ApplyWithdrawal(amount);
            _repository.Update(account);
        }

        public decimal GetBalance(int accountId)
        {
            var account = GetAccountById(accountId);
            if (account == null) throw new InvalidOperationException("Account not found");
            return account.Balance;
        }

        public void Transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            // delegate to SacamBankRepository which enforces the 70% fee
            _repository.Transfer(fromAccountId, toAccountId, amount);
        }
    }
}
