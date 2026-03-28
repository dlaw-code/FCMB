using Dapper;
using FCMB.Application.Interfaces;
using FCMB.Domain.Entities;
using FCMB.Infrastructure.Data;

namespace FCMB.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly DapperContext _context;

    public TransactionRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetAccountByNumberAsync(string accountNumber)
    {
        const string sql = @"
            SELECT AccountId, AccountNumber, CustomerId, AccountBalance, AccountOpenDate
            FROM AccountData
            WHERE AccountNumber = @AccountNumber";

        using var conn = _context.CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<Account>(sql, new { AccountNumber = accountNumber });
    }

    public async Task<Customer?> GetCustomerByIdAsync(long customerId)
    {
        const string sql = @"
            SELECT CustomerId, CustomerName, CustomerType, DateCreated
            FROM CustomerData
            WHERE CustomerId = @CustomerId";

        using var conn = _context.CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<Customer>(sql, new { CustomerId = customerId });
    }

    public async Task<IEnumerable<Account>> GetAccountsByCustomerIdAsync(long customerId)
    {
        const string sql = @"
            SELECT AccountId, AccountNumber, CustomerId, AccountBalance, AccountOpenDate
            FROM AccountData
            WHERE CustomerId = @CustomerId";

        using var conn = _context.CreateConnection();
        return await conn.QueryAsync<Account>(sql, new { CustomerId = customerId });
    }

    public async Task<IEnumerable<Transaction>> GetMonthlyTransactionsByAccountsAsync(
        IEnumerable<string> accountNumbers, int year, int month)
    {
        const string sql = @"
            SELECT TransactionId, AccountNumber, Amount, DiscountedAmount, Rate, TransactionDate
            FROM TransactionData
            WHERE AccountNumber IN @AccountNumbers
              AND YEAR(TransactionDate)  = @Year
              AND MONTH(TransactionDate) = @Month";

        using var conn = _context.CreateConnection();
        return await conn.QueryAsync<Transaction>(sql, new { AccountNumbers = accountNumbers, Year = year, Month = month });
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByAccountAsync(string accountNumber)
    {
        const string sql = @"
            SELECT TransactionId, AccountNumber, Amount, DiscountedAmount, Rate, TransactionDate
            FROM TransactionData
            WHERE AccountNumber = @AccountNumber
            ORDER BY TransactionDate DESC";

        using var conn = _context.CreateConnection();
        return await conn.QueryAsync<Transaction>(sql, new { AccountNumber = accountNumber });
    }

    public async Task<int> InsertTransactionAsync(Transaction transaction)
    {
        const string sql = @"
            DECLARE @NewId INT = (SELECT ISNULL(MAX(TransactionId), 0) + 1 FROM TransactionData);

            INSERT INTO TransactionData (TransactionId, AccountNumber, Amount, DiscountedAmount, Rate, TransactionDate)
            VALUES (@NewId, @AccountNumber, @Amount, @DiscountedAmount, @Rate, @TransactionDate);

            SELECT @NewId;";

        using var conn = _context.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new
        {
            transaction.AccountNumber,
            transaction.Amount,
            transaction.DiscountedAmount,
            transaction.Rate,
            transaction.TransactionDate
        });
    }
}
