namespace STM.Domain.Entities;

public class User : AuditableEntity<Guid>
{
    public string CitizenshipId { get; set; }
    public string? CitizenshipIdImage { get; set; }
    public DateTime? CitizenshipIdIssueDate { get; set; }

    public string Username { get; set; }

    public string? FullName { get; set; }

    public DateTime? DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string Email { get; set; }
    public string? Avatar { get; set; }
    public string? Address { get; set; }

    public string Password { get; set; }

    public AccountType AccountType { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;

    public bool IsDeleted { get; set; }

    public User()
    {
        Id = Guid.CreateVersion7();
    }
}
