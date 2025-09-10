using STM.Application.Common.Repositories.Models;

namespace STM.Application.Common.Models;

[MailTemplate(MailTemplate.Otp, "Mã OTP xác thực")]
public class OtpMailModel
{
    public string Code { get; set; }
    public int ExpiryMinutes { get; set; }
}