
namespace STM.Domain.Entities
{
    public class UserActiveHistory : AuditableEntity<Guid>
    {
        public UserActiveHistory()
        {
            Id = Guid.NewGuid();
        }
        public Guid UserId { get; set; }
        public Guid ProductId { get; set; }
        public ActivityType ActivityType { get; set; }
        public int? ActiveValue { get; set; }
        public string? Device { get; set; } = null!;
        public string? IpAddress { get; set; } = null!;
        public string? Referrer { get; set; } = null!;
        



    }

    public enum ActivityType
    {
        View = 1,
        AddToCart = 2,
        Like = 3,
        Share = 4,
        Comment = 5,
        Purchase = 6,
    }
}
