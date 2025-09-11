using STM.Domain.Common;

namespace STM.Domain.Entities;

public class RefreshToken : Entity<Guid>
{
    public RefreshToken()
    {
        Id = Guid.CreateVersion7();
    }

    public Guid UserId { get; set; }
    public string Token { get; set; } = null!;
    public DateTime ExpiresOnUtc { get; set; }
    public bool IsActive => DateTime.UtcNow < ExpiresOnUtc;
}