using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<BankAccountDto>> GetAll()
        {
            return Ok(_accountService.GetAllAccounts());
        }

        [HttpGet("{id:int}")]
        public ActionResult<BankAccountDto> GetById(int id)
        {
            var account = _accountService.GetAccountById(id);
            return account is null ? NotFound() : Ok(account);
        }

        [HttpPost]
        public ActionResult<BankAccountDto> Create([FromBody] CreateAccountDto dto)
        {
            var created = _accountService.CreateAccount(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPost("{id:int}/deposit")]
        public IActionResult Deposit(int id, [FromBody] DepositDto dto)
        {
            _accountService.Deposit(id, dto);
            return NoContent();
        }

        [HttpPost("{id:int}/withdraw")]
        public IActionResult Withdraw(int id, [FromBody] WithdrawDto dto)
        {
            _accountService.Withdraw(id, dto);
            return NoContent();
        }

        [HttpGet("{id:int}/balance")]
        public ActionResult<decimal> GetBalance(int id)
        {
            return Ok(_accountService.GetBalance(id));
        }

        [HttpPost("{id:int}/transfer")]
        public IActionResult Transfer(int id, [FromBody] TransferDto dto)
        {
            _accountService.Transfer(id, dto);
            return NoContent();
        }
    }
}
