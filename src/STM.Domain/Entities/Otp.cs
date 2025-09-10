using System.ComponentModel.DataAnnotations;

namespace STM.Domain.Entities;

public class Otp
{
    [EmailAddress]
    public required string Email { get; set; }
    public required string Code { get; set; }
    public required DateTime ExpiryDate { get; set; }
    public bool IsDelete { get; set; } = false;
}
