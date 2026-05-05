using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using BankingApp.Domain.Entities;
using BankingApp.Domain.Interfaces;

namespace BankingApp.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IBankAccountRepository _repository;

        public AccountService(IBankAccountRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<BankAccountDto> GetAllAccounts()
        {
            return _repository.GetAll().Select(MapToDto);
        }

        public BankAccountDto? GetAccountById(int id)
        {
            var account = _repository.GetById(id);
            return account is null ? null : MapToDto(account);
        }

        public BankAccountDto CreateAccount(CreateAccountDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.OwnerName))
                throw new ArgumentException("Owner name is required", nameof(dto.OwnerName));

            var account = new BankAccount
            {
                OwnerName = dto.OwnerName,
                Balance = dto.InitialBalance
            };

            var created = _repository.Add(account);
            return MapToDto(created);
        }

        public void Deposit(int accountId, DepositDto dto)
        {
            var account = _repository.GetById(accountId)
                  ?? throw new InvalidOperationException("Account not found");

            account.ApplyDeposit(dto.Amount);
            _repository.Update(account);
        }

        public void Withdraw(int accountId, WithdrawDto dto)
        {
            var account = _repository.GetById(accountId)
                          ?? throw new InvalidOperationException("Account not found");

            account.ApplyWithdrawal(dto.Amount);
            _repository.Update(account);
        }

        public decimal GetBalance(int accountId)
        {
            var account = _repository.GetById(accountId)
            ?? throw new InvalidOperationException("Account not found");

            return account.Balance;
        }

        public void Transfer(int fromAccountId, TransferDto dto)
        {
            _repository.Transfer(fromAccountId, dto.ToAccountId, dto.Amount);
        }

        private static BankAccountDto MapToDto(BankAccount account) => new()
        {
            Id = account.Id,
            OwnerName = account.OwnerName,
            Balance = account.Balance,
            CreatedAt = account.CreatedAt
        };
    }
}
