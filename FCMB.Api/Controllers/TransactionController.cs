using FCMB.Api.Routes;
using FCMB.Application.DTOs.Requests;
using FCMB.Application.DTOs.Responses;
using FCMB.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FCMB.Api.Controllers;

[ApiController]
public class TransactionController : ControllerBase
{
    private readonly ITransactionService _service;
    private readonly ILogger<TransactionController> _logger;

    public TransactionController(ITransactionService service, ILogger<TransactionController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost(ApiRoutes.Transactions.TRANSFER)]
    public async Task<ActionResult<AddResObj<TransactionObj>>> ProcessTransfer([FromBody] TransferRequest request)
    {
        try
        {
            var result = await _service.ProcessTransferAsync(request);
            if (result.Status.IsSuccessful)
                return Ok(result);

            return BadRequest(result);
        }
        catch (Exception ex)
        {
            var errorCode = Guid.NewGuid().ToString("N")[..5].ToUpper();
            _logger.LogError(ex, "ErrorID: {ErrorCode} | {Message}", errorCode, ex.Message);
            return BadRequest(new AddResObj<TransactionObj>
            {
                Status = new APIResponseStatus
                {
                    IsSuccessful = false,
                    Message = new APIResponseMessage
                    {
                        FriendlyMessage = "An error occurred while processing the transfer.",
                        TechnicalMessage = ex.Message,
                        MessageId = errorCode
                    }
                }
            });
        }
    }

    [HttpPost(ApiRoutes.Transactions.AIRTIME)]
    public async Task<ActionResult<AddResObj<TransactionObj>>> ProcessAirtime([FromBody] AirtimeRequest request)
    {
        try
        {
            var result = await _service.ProcessAirtimeAsync(request);
            if (result.Status.IsSuccessful)
                return Ok(result);

            return BadRequest(result);
        }
        catch (Exception ex)
        {
            var errorCode = Guid.NewGuid().ToString("N")[..5].ToUpper();
            _logger.LogError(ex, "ErrorID: {ErrorCode} | {Message}", errorCode, ex.Message);
            return BadRequest(new AddResObj<TransactionObj>
            {
                Status = new APIResponseStatus
                {
                    IsSuccessful = false,
                    Message = new APIResponseMessage
                    {
                        FriendlyMessage = "An error occurred while processing the airtime purchase.",
                        TechnicalMessage = ex.Message,
                        MessageId = errorCode
                    }
                }
            });
        }
    }

    [HttpGet(ApiRoutes.Transactions.GET_BY_ACCOUNT)]
    public async Task<ActionResult<AddResObj<IEnumerable<TransactionObj>>>> GetTransactionsByAccount([FromRoute] string accountNumber)
    {
        try
        {
            var result = await _service.GetTransactionsByAccountAsync(accountNumber);
            if (result.Status.IsSuccessful)
                return Ok(result);

            return BadRequest(result);
        }
        catch (Exception ex)
        {
            var errorCode = Guid.NewGuid().ToString("N")[..5].ToUpper();
            _logger.LogError(ex, "ErrorID: {ErrorCode} | {Message}", errorCode, ex.Message);
            return BadRequest(new AddResObj<IEnumerable<TransactionObj>>
            {
                Status = new APIResponseStatus
                {
                    IsSuccessful = false,
                    Message = new APIResponseMessage
                    {
                        FriendlyMessage = "An error occurred while retrieving transactions.",
                        TechnicalMessage = ex.Message,
                        MessageId = errorCode
                    }
                }
            });
        }
    }
}
