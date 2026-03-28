namespace FCMB.Application.DTOs.Requests;

public class AirtimeRequest
{
    public string SourceAccount { get; set; } = string.Empty;
    public string NetworkProvider { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
}
