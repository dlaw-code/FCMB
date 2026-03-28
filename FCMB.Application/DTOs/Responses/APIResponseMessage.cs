namespace FCMB.Application.DTOs.Responses;

public class APIResponseMessage
{
    public string? FriendlyMessage { get; set; }
    public string? TechnicalMessage { get; set; }
    public string? MessageId { get; set; }
    public string? SearchResultMessage { get; set; }
    public string? ShortErrorMessage { get; set; }
}
