using Microsoft.AspNetCore.Mvc;
using BankingAppWithoutCleanArchitecture.Services;
using BankingAppWithoutCleanArchitecture.Models;

namespace BankingAppWithoutCleanArchitecture.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly AccountService _accountService;

        public AccountsController(AccountService accountService)
        {
            // Now injected via dependency injection instead of direct instantiation
            _accountService = accountService;
        }

        [HttpGet]
        public IEnumerable<BankAccount> GetAll() => _accountService.GetAllAccounts();

        [HttpGet("{id}")]
        public ActionResult<BankAccount> Get(int id)
        {
            var acc = _accountService.GetAccountById(id);
            if (acc == null) return NotFound();
            return acc;
        }

        [HttpPost]
        public ActionResult<BankAccount> Create([FromBody] CreateAccountRequest request)
        {
            var created = _accountService.CreateAccount(request.OwnerName, request.InitialBalance);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPost("{id}/deposit")]
        public ActionResult Deposit(int id, [FromQuery] decimal amount)
        {
            try
            {
                _accountService.Deposit(id, amount);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/withdraw")]
        public ActionResult Withdraw(int id, [FromQuery] decimal amount)
        {
            try
            {
                _accountService.Withdraw(id, amount);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}/balance")]
        public ActionResult<decimal> GetBalance(int id)
        {
            try
            {
                return _accountService.GetBalance(id);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("transfer")]
        public ActionResult Transfer([FromQuery] int fromId, [FromQuery] int toId, [FromQuery] decimal amount)
        {
            try
            {
                _accountService.Transfer(fromId, toId, amount);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class CreateAccountRequest
    {
        public string OwnerName { get; set; } = string.Empty;
        public decimal InitialBalance { get; set; }
    }
}
