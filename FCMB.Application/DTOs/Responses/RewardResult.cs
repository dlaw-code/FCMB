namespace FCMB.Application.DTOs.Responses;

public class RewardResult
{
    public int PointsEarned { get; set; }
    public int TotalMonthlyPoints { get; set; }
    public int QualifyingTransferCount { get; set; }
    public bool CashbackEarned { get; set; }
    public decimal CashbackAmount { get; set; }
    public bool AirtimeRewardEarned { get; set; }
    public decimal AirtimeRewardAmount { get; set; }
    public string RewardMessage { get; set; } = string.Empty;
}
