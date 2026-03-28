using FCMB.Application.DTOs.Requests;
using FCMB.Application.DTOs.Responses;

namespace FCMB.Application.Interfaces;

public interface ITransactionService
{
    Task<AddResObj<TransactionObj>> ProcessTransferAsync(TransferRequest request);
    Task<AddResObj<TransactionObj>> ProcessAirtimeAsync(AirtimeRequest request);
    Task<AddResObj<IEnumerable<TransactionObj>>> GetTransactionsByAccountAsync(string accountNumber);
}
