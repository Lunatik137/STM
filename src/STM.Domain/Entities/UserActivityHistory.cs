
namespace STM.Domain.Entities
{
    public class UserActivityHistory : AuditableEntity<Guid>
    {
        public UserActivityHistory()
        {
            Id = Guid.NewGuid();
        }
        public Guid UserId { get; set; }
        public Guid? LinkedEntityId { get; set; }
        public ActivityType ActivityType { get; set; }
        public int? ActiveValue { get; set; }
        public string? Device { get; set; } = null!;
        public string? IpAddress { get; set; } = null!;
        public string? Referrer { get; set; } = null!;

        public string? SearchText { get; set; } = null!;



    }

    public enum ActivityType
    {
        View = 1,
        AddToCart = 2,
        Like = 3,
        Share = 4,
        Comment = 5,
        Purchase = 6,
        Search = 7
    }
}
