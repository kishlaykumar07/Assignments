using Microsoft.AspNetCore.Mvc;
using MoneyTransferAPI.DTOs;
using MoneyTransferAPI.Services;
using System;
using System.Threading.Tasks;

namespace MoneyTransferAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransferController : ControllerBase
    {
        private readonly ITransferService _transferService;

        public TransferController(ITransferService transferService)
        {
            _transferService = transferService;
        }

        /// <summary>
        /// Transfer money from source account to target account
        /// </summary>
        /// <param name="request">Transfer request details</param>
        /// <returns>Transfer response with transaction details</returns>
        [HttpPost]
        public async Task<ActionResult<TransferResponseDto>> TransferMoney([FromBody] TransferRequestDto request)
        {
            try
            {
                var response = await _transferService.TransferMoneyAsync(request);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred during the transfer", details = ex.Message });
            }
        }

        /// <summary>
        /// Get account balance
        /// </summary>
        /// <param name="accountId">Account ID</param>
        /// <returns>Account balance details</returns>
        [HttpGet("account/{accountId}/balance")]
        public async Task<ActionResult<AccountBalanceDto>> GetAccountBalance(Guid accountId)
        {
            try
            {
                var balance = await _transferService.GetAccountBalanceAsync(accountId);
                return Ok(balance);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred", details = ex.Message });
            }
        }
    }
}
