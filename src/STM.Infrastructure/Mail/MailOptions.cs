namespace STM.Infrastructure.Mail;

public class MailOptions
{
    public const string Mail = "Mail";
    public string Host { get; set; } = null!;
    public int Port { get; set; }
    public bool UseAuthentication { get; set; }
    public string UserName { get; set; } = null!;
    public string Password { get; set; } = null!;
}