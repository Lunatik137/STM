using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IOtpRepository
{
    string Upsert(Otp otp);
    string GetByEmail(string email, out Otp? otp);
}
