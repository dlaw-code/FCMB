using FCMB.Application.DTOs.Requests;
using FCMB.Application.DTOs.Responses;
using FCMB.Application.Interfaces;
using FCMB.Domain.Entities;

namespace FCMB.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repo;

    private const decimal CorporateThreshold = 120_000m;
    private const decimal IndividualThreshold = 25_000m;
    private const int CorporateBasePoints = 3;
    private const int IndividualBasePoints = 2;
    private const int CorporateCashbackThreshold = 90;
    private const decimal CorporateCashbackAmount = 7_500m;
    private const int IndividualAirtimeTrigger = 7;
    private const decimal IndividualAirtimeAmount = 1_500m;
    private const int TenureMultiplierCap = 4;
    private const double TenureYearsRequired = 4.0;

    public TransactionService(ITransactionRepository repo)
    {
        _repo = repo;
    }

    public async Task<AddResObj<TransactionObj>> ProcessTransferAsync(TransferRequest request)
    {
        var account = await _repo.GetAccountByNumberAsync(request.SourceAccount);
        if (account == null)
            return Fail<TransactionObj>("Source account not found.");

        var customer = await _repo.GetCustomerByIdAsync(account.CustomerId);
        if (customer == null)
            return Fail<TransactionObj>("Customer not found.");

        var now = DateTime.Now;

        var allAccounts = await _repo.GetAccountsByCustomerIdAsync(customer.CustomerId);
        var accountNumbers = allAccounts.Select(a => a.AccountNumber).ToList();
        var monthlyTransactions = await _repo.GetMonthlyTransactionsByAccountsAsync(accountNumbers, now.Year, now.Month);

        var reward = CalculateReward(customer, request.Amount, monthlyTransactions);

        var transaction = new Transaction
        {
            AccountNumber = request.SourceAccount,
            Amount = request.Amount,
            DiscountedAmount = request.Amount,
            Rate = 0,
            TransactionDate = now
        };

        var newId = await _repo.InsertTransactionAsync(transaction);

        var result = new TransactionObj
        {
            TransactionId = newId,
            AccountNumber = request.SourceAccount,
            Amount = request.Amount,
            DiscountedAmount = request.Amount,
            Rate = 0,
            TransactionDate = now,
            TransactionType = "FundTransfer",
            Reward = reward
        };

        return Success(result);
    }

    public async Task<AddResObj<TransactionObj>> ProcessAirtimeAsync(AirtimeRequest request)
    {
        var account = await _repo.GetAccountByNumberAsync(request.SourceAccount);
        if (account == null)
            return Fail<TransactionObj>("Source account not found.");

        var now = DateTime.Now;

        var transaction = new Transaction
        {
            AccountNumber = request.SourceAccount,
            Amount = request.Amount,
            DiscountedAmount = request.Amount,
            Rate = 0,
            TransactionDate = now
        };

        var newId = await _repo.InsertTransactionAsync(transaction);

        var result = new TransactionObj
        {
            TransactionId = newId,
            AccountNumber = request.SourceAccount,
            Amount = request.Amount,
            DiscountedAmount = request.Amount,
            Rate = 0,
            TransactionDate = now,
            TransactionType = "AirtimePurchase",
            Reward = null  // airtime transactions do not earn rewards
        };

        return Success(result);
    }

    public async Task<AddResObj<IEnumerable<TransactionObj>>> GetTransactionsByAccountAsync(string accountNumber)
    {
        var account = await _repo.GetAccountByNumberAsync(accountNumber);
        if (account == null)
            return Fail<IEnumerable<TransactionObj>>("Account not found.");

        var transactions = await _repo.GetTransactionsByAccountAsync(accountNumber);

        var result = transactions.Select(t => new TransactionObj
        {
            TransactionId = t.TransactionId,
            AccountNumber = t.AccountNumber,
            Amount = t.Amount,
            DiscountedAmount = t.DiscountedAmount,
            Rate = t.Rate,
            TransactionDate = t.TransactionDate,
            TransactionType = "FundTransfer"
        });

        return Success(result);
    }

    // ─── Reward Calculation ───────────────────────────────────────────────────

    private RewardResult CalculateReward(Customer customer, decimal amount, IEnumerable<Transaction> monthlyTransactions)
    {
        var reward = new RewardResult();
        var isCorporate = customer.CustomerType.Equals("BUSINESS", StringComparison.OrdinalIgnoreCase);
        var threshold = isCorporate ? CorporateThreshold : IndividualThreshold;

        // Transfer does not qualify — no reward
        if (amount <= threshold)
            return reward;

        var tenureYears = (DateTime.Now - customer.DateCreated).TotalDays / 365.25;
        var hasLoyaltyMultiplier = tenureYears > TenureYearsRequired;

        // Count qualifying transfers this month BEFORE this transaction
        var priorQualifying = monthlyTransactions.Count(t => t.Amount > threshold);
        var basePoints = isCorporate ? CorporateBasePoints : IndividualBasePoints;

        // Apply tenure multiplier for first 4 qualifying transfers
        var pointsEarned = (hasLoyaltyMultiplier && priorQualifying < TenureMultiplierCap)
            ? basePoints * 2
            : basePoints;

        reward.PointsEarned = pointsEarned;
        reward.QualifyingTransferCount = priorQualifying + 1;

        if (isCorporate)
        {
            var priorPoints = CalculateTotalMonthlyPoints(monthlyTransactions, threshold, hasLoyaltyMultiplier, basePoints);
            var totalPoints = priorPoints + pointsEarned;
            reward.TotalMonthlyPoints = totalPoints;

            if (totalPoints >= CorporateCashbackThreshold)
            {
                reward.CashbackEarned = true;
                reward.CashbackAmount = CorporateCashbackAmount;
                reward.RewardMessage = "Congratulations! You have earned a ₦7,500 cashback reward this month.";
            }
        }
        else
        {
            // Airtime triggered on the transfer AFTER the 7th qualifying transfer
            if (priorQualifying == IndividualAirtimeTrigger)
            {
                reward.AirtimeRewardEarned = true;
                reward.AirtimeRewardAmount = IndividualAirtimeAmount;
                reward.RewardMessage = "Congratulations! You have earned a ₦1,500 airtime reward.";
            }
        }

        return reward;
    }

    private int CalculateTotalMonthlyPoints(
        IEnumerable<Transaction> transactions,
        decimal threshold,
        bool hasLoyaltyMultiplier,
        int basePoints)
    {
        int totalPoints = 0;
        int qualifyingCount = 0;

        foreach (var t in transactions.Where(t => t.Amount > threshold).OrderBy(t => t.TransactionDate))
        {
            var points = (hasLoyaltyMultiplier && qualifyingCount < TenureMultiplierCap)
                ? basePoints * 2
                : basePoints;

            totalPoints += points;
            qualifyingCount++;
        }

        return totalPoints;
    }

    // ─── Response Helpers ─────────────────────────────────────────────────────

    private AddResObj<T> Success<T>(T data) => new()
    {
        response = data,
        Status = new() { IsSuccessful = true, Message = new() { FriendlyMessage = "Successful" } }
    };

    private AddResObj<T> Fail<T>(string message) => new()
    {
        Status = new() { IsSuccessful = false, Message = new() { FriendlyMessage = message } }
    };
}
