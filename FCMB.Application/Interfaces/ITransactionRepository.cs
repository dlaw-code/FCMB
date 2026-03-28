using FCMB.Domain.Entities;

namespace FCMB.Application.Interfaces;

public interface ITransactionRepository
{
    Task<Account?> GetAccountByNumberAsync(string accountNumber);
    Task<Customer?> GetCustomerByIdAsync(long customerId);
    Task<IEnumerable<Account>> GetAccountsByCustomerIdAsync(long customerId);
    Task<IEnumerable<Transaction>> GetMonthlyTransactionsByAccountsAsync(IEnumerable<string> accountNumbers, int year, int month);
    Task<IEnumerable<Transaction>> GetTransactionsByAccountAsync(string accountNumber);
    Task<int> InsertTransactionAsync(Transaction transaction);
}
