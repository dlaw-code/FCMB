namespace FCMB.Application.DTOs.Responses;

public class APIResponseStatus
{
    public bool IsSuccessful { get; set; }
    public string? CustomToken { get; set; }
    public string? CustomSetting { get; set; }
    public APIResponseMessage Message { get; set; } = new();
}
