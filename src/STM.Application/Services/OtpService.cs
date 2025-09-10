using BSS;
using STM.Application.Common;
using STM.Application.Common.Models;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IOtpService
{
    string SendOtp(string email);
}

public class OtpService : IOtpService
{
    private readonly IUnitOfWork _unitOfWork;

    public OtpService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public string SendOtp(string email)
    {
        var code = OtpGenerator.Generate(6);
        const int expriryMinutes = 5;
        var msg = "";
        try
        {
            _unitOfWork.Begin();

            msg = _unitOfWork.Users.FindByEmail(email, out User? user);
            if (msg.Length > 0) return msg;
            if (user == null)
                return "Email không tồn tại".ToMessageForUser();

            msg = _unitOfWork.Otps.GetByEmail(email, out Otp? existingOtp);
            if (msg.Length > 0) return msg;

            if (existingOtp != null && !existingOtp.IsDelete && existingOtp.ExpiryDate > DateTime.UtcNow)
                return $"Mã OTP đã được gửi tới email {email}".ToMessageForUser();

            msg = _unitOfWork.Otps.Upsert(new Otp
            {
                Email = email,
                Code = code,
                ExpiryDate = DateTime.UtcNow.AddMinutes(expriryMinutes)
            });
            if (msg.Length > 0) return msg;

            msg = _unitOfWork.Mails.Add(new OtpMailModel
            {
                Code = code,
                ExpiryMinutes = expriryMinutes
            }.ToMailRecord(email));
            if (msg.Length > 0) return msg;

            _unitOfWork.Commit();
            return string.Empty;
        }
        finally
        {
            if (msg.Length > 0) _unitOfWork.Rollback();
        }
    }
}