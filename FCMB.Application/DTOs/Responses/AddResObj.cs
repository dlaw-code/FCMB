namespace FCMB.Application.DTOs.Responses;

public class AddResObj<T>
{
    public T? response { get; set; }
    public APIResponseStatus Status { get; set; } = new();
}
