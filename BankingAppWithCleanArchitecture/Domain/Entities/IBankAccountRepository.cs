using BankingApp.Domain.Entities;

namespace BankingApp.Domain.Interfaces
{
    public interface IBankAccountRepository
    {
        IEnumerable<BankAccount> GetAll();
        BankAccount? GetById(int id);
        BankAccount Add(BankAccount account);
        void Update(BankAccount account);
        void Delete(int id);
        void Transfer(int fromAccountId, int toAccountId, decimal amount);
    }
}
