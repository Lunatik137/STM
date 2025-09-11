namespace STM.Application.Common.Repositories.Models;

public class MailRecord
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string To { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string Body { get; set; } = null!;
    public MailStatus Status { get; set; } = MailStatus.Pending;
    public MailTemplate Template { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum MailStatus
{
    Pending,
    Sent,
    Failed
}

public enum MailTemplate
{
    AcceptMeeting,
    CancelMeeting,
    NotifyMeeting,
    RegisterMeeting,
    ResetPassword,
    NotifyNewStaff,
    Otp,
    NotifyNewUser
}
