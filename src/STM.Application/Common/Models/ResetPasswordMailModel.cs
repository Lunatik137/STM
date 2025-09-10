using STM.Application.Common.Repositories.Models;

namespace STM.Application.Common.Models;

[MailTemplate(MailTemplate.ResetPassword, "Đặt lại mật khẩu")]
public record ResetPasswordMailModel(string? Username, string NewPassword);