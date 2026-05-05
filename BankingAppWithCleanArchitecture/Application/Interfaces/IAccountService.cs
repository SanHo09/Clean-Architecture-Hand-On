using BankingApp.Application.DTOs;

namespace BankingApp.Application.Interfaces
{
    public interface IAccountService
    {
        IEnumerable<BankAccountDto> GetAllAccounts();
        BankAccountDto? GetAccountById(int id);
        BankAccountDto CreateAccount(CreateAccountDto dto);
        void Deposit(int accountId, DepositDto dto);
        void Withdraw(int accountId, WithdrawDto dto);
        decimal GetBalance(int accountId);
        void Transfer(int fromAccountId, TransferDto dto);
    }
}
