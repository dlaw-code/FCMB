namespace FCMB.Application.DTOs.Responses;

public class TransactionObj
{
    public int TransactionId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal DiscountedAmount { get; set; }
    public decimal Rate { get; set; }
    public DateTime TransactionDate { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public RewardResult? Reward { get; set; }
}
