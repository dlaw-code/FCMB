namespace FCMB.Domain.Entities;

public class Customer
{
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerType { get; set; } = string.Empty;  // BUSINESS | RETAIL
    public DateTime DateCreated { get; set; }
}
